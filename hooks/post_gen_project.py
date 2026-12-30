"""Finish the generated solution: remove unused files, and set up the workflows and the repository."""

import json
import os
import re
import shutil
import subprocess
import sys
from pathlib import Path

AREA = "{{ cookiecutter.area_name }}"
SLUG = AREA.lower()
MONO = "{{ cookiecutter.repo_model }}" == "MonoRepo"
TEMPLATE_URL = "https://github.com/Stillpoint-Software/project.cookiecutter.git"
TEMPLATE_FOLDER = r"{{ cookiecutter._repo_dir }}"
DOMAIN = "{{ cookiecutter.domain_name }}"
ENTITY = "{{ cookiecutter.entity_name }}"
POSTGRES = "{{ cookiecutter.database }}" == "PostgreSql"

# Paths that stay only when the condition is true.
KEEP = {
    "src/Hosting/Configuration/TelemetryExtensions.cs": {{ cookiecutter.include_opentelemetry }},
    f"src/{DOMAIN}.Api/Configuration/OpenApiExtensions.cs": {{ cookiecutter.include_openapi }},
    f"src/{DOMAIN}.Api/Configuration/AuthenticationExtensions.cs": {{ cookiecutter.include_oauth }},
    "src/Hosting/Configuration/KeyVaultExtensions.cs": {{ cookiecutter.include_azure_key_vault }},
    f"src/{DOMAIN}/Abstractions/ICurrentUser.cs": {{ cookiecutter.include_audit }},
    f"src/{DOMAIN}.Api/Configuration/HttpCurrentUser.cs": {{ cookiecutter.include_audit }},
    f"src/{DOMAIN}.Persistence/{ENTITY}Audit.cs": {{ cookiecutter.include_audit }},
    f"tests/{DOMAIN}.Api.Tests/AuthenticationTests.cs": {{ cookiecutter.include_oauth }},
    f"tests/{DOMAIN}.Api.Tests/TestTokens.cs": {{ cookiecutter.include_oauth }},
    f"src/{DOMAIN}.Persistence/{DOMAIN}DbContext.cs": POSTGRES,
    f"src/{DOMAIN}.Persistence/MongoMappings.cs": not POSTGRES,
    "src/Migrations/Resources": POSTGRES,
    "docs/site": {{ cookiecutter.include_docs }},
    "docs/starlight": {{ cookiecutter.include_docs }},
    ".github/workflows/docs.yml": {{ cookiecutter.include_docs }},
    "LICENSE": "{{ cookiecutter.license }}" == "MIT",
}


def remove(path: Path) -> None:
    if path.is_dir():
        shutil.rmtree(path)
    else:
        path.unlink()
    # Do not leave an empty folder behind.
    if not any(path.parent.iterdir()):
        path.parent.rmdir()


for relative, keep in KEEP.items():
    if not keep:
        remove(Path(relative))


# The right order of the using lines depends on the company name.
USINGS = re.compile(r"\A(?:using [\w.]+;\n)+")


def using_key(line: str) -> tuple[bool, list[str]]:
    name = line[len("using "):-1]
    return name.split(".")[0] != "System", name.lower().split(".")


for source in Path(".").rglob("*.cs"):
    # newline="" keeps the line endings as they are.
    with source.open(encoding="utf-8", newline="") as file:
        text = file.read()
    newline = "\r\n" if "\r\n" in text else "\n"
    text = text.replace("\r\n", "\n")
    ordered = USINGS.sub(lambda m: "\n".join(sorted(m[0].splitlines(), key=using_key)) + "\n", text)
    if ordered != text:
        with source.open("w", encoding="utf-8", newline="") as file:
            file.write(ordered.replace("\n", newline))


def git(*args: str, cwd: str = ".") -> str | None:
    """Return the output of a git command, or None when it fails."""
    try:
        done = subprocess.run(["git", *args], cwd=cwd, capture_output=True, text=True, encoding="utf-8")
    except FileNotFoundError:
        return None
    return done.stdout.strip() if done.returncode == 0 else None


# Remember the answers and the template version, for tools/update_solution.py in the template.
ANSWERS = json.loads(r"""{{ cookiecutter | tojson }}""")
settings = {
    "template": TEMPLATE_URL,
    "commit": git("rev-parse", "HEAD", cwd=TEMPLATE_FOLDER),
    "answers": {key: value for key, value in ANSWERS.items() if not key.startswith("_")},
}
with open(".cookiecutter.json", "w", encoding="utf-8", newline="\n") as file:
    file.write(json.dumps(settings, indent=2) + "\n")

# GitHub reads workflows only from the root of the repository.
solution = Path(".").resolve()
enclosing = git("rev-parse", "--show-toplevel", cwd=str(solution.parent))
if not MONO:
    root = solution
elif enclosing:
    root = Path(enclosing).resolve()
else:
    root = solution.parent

PLACEHOLDERS = {
    "__SOLUTION__": AREA,
    "__SLUG__": SLUG,
    "__PATH__": solution.relative_to(root).as_posix(),
    "__PREFIX__": f"{SLUG}-" if MONO else "",
    "__TAG__": f"{SLUG}/" if MONO else "",
    "__API__": f"src/{DOMAIN}.Api",
}
# A line that ends with a marker stays only when its condition is true.
MARKERS = {" #mono": MONO, " #openapi": {{ cookiecutter.include_openapi }}}


def finish_workflow(text: str) -> str:
    lines = []
    for line in text.splitlines():
        marker = next((m for m in MARKERS if line.endswith(m)), "")
        if not marker or MARKERS[marker]:
            lines.append(line.removesuffix(marker))
    text = "\n".join(lines) + "\n"
    for placeholder, value in PLACEHOLDERS.items():
        text = text.replace(placeholder, value)
    return text


targets = {}
for workflow in sorted(Path(".github/workflows").glob("*.yml")):
    # All solutions share docs.yml, which finds each site itself.
    shared = workflow.name == "docs.yml"
    name = f"{SLUG}-{workflow.name}" if MONO and not shared else workflow.name
    target = root / ".github" / "workflows" / name
    if MONO and target.exists():
        ours = target.read_text(encoding="utf-8").startswith("# Generated by project.cookiecutter.")
        if not (shared and ours):
            sys.exit(f"{target} already exists. Rename it, then generate {AREA} again.")
    targets[workflow] = target

for workflow, target in targets.items():
    text = finish_workflow(workflow.read_text(encoding="utf-8"))
    target.parent.mkdir(parents=True, exist_ok=True)
    with target.open("w", encoding="utf-8", newline="\n") as file:
        file.write(text)

if MONO:
    shutil.rmtree(".github")
    print(f"Added {AREA} and its workflows to {root}. Nothing is staged or committed.")
elif enclosing:
    print(f"{solution} is inside another repository, so no new one was created.")
elif not os.environ.get("CI") and git("init", "-b", "main") is not None:
    git("add", "-A")
    if git("commit", "-m", f"Create {AREA} from project.cookiecutter") is None:
        print("Created a repository, but git could not commit. Make the first commit yourself.")
