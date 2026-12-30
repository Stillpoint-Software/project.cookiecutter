"""Finish the generated solution: remove unused files, and sort the using lines."""

import re
import shutil
from pathlib import Path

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
