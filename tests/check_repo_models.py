#!/usr/bin/env python
"""Check both repository models, the version numbers and template updates.

Needs git and the nbgv tool. Builds nothing, see check_variants.py for that.

Usage:
    python tests/check_repo_models.py
"""

from __future__ import annotations

import json
import os
import subprocess
import sys
import tempfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
IDENTITY = {
    "GIT_AUTHOR_NAME": "test",
    "GIT_AUTHOR_EMAIL": "test@localhost",
    "GIT_COMMITTER_NAME": "test",
    "GIT_COMMITTER_EMAIL": "test@localhost",
    "GIT_CONFIG_COUNT": "1",
    "GIT_CONFIG_KEY_0": "core.safecrlf",
    "GIT_CONFIG_VALUE_0": "false",
}
# Without CI, the template creates the repository of a single solution.
ENVIRONMENT = {k: v for k, v in os.environ.items() if k != "CI"} | IDENTITY | {"PYTHONUTF8": "1"}


def run(*args: str, cwd: Path, fails: bool = False) -> str:
    done = subprocess.run(
        args, cwd=cwd, env=ENVIRONMENT, text=True, encoding="utf-8", errors="replace",
        stdout=subprocess.PIPE, stderr=subprocess.STDOUT,
    )
    assert (done.returncode != 0) == fails, f"{' '.join(args)} exited with {done.returncode}:\n{done.stdout}"
    return done.stdout.strip()


def generate(template: Path, folder: Path, model: str, area: str, domain: str, fails: bool = False) -> str:
    return run(
        sys.executable, "-m", "cookiecutter", str(template), "--no-input", "-o", str(folder),
        f"repo_model={model}", "company_name=Acme", f"area_name={area}", f"domain_name={domain}",
        cwd=folder, fails=fails,
    )


def workflows(root: Path) -> list[str]:
    return sorted(path.name for path in (root / ".github" / "workflows").iterdir())


def commit(root: Path, message: str) -> None:
    run("git", "add", "-A", cwd=root)
    run("git", "commit", "-q", "-m", message, cwd=root)


def version(solution: Path) -> str:
    return run("nbgv", "get-version", "--variable", "SimpleVersion", cwd=solution)


def edit(path: Path, old: str, new: str) -> None:
    text = path.read_text(encoding="utf-8")
    assert old in text, f"{path} does not contain {old}"
    path.write_text(text.replace(old, new, 1), encoding="utf-8")


def copy_template(temp: Path) -> Path:
    """Clone the committed template, then add the changes that are not committed yet."""
    template = temp / "template"
    run("git", "clone", "-q", str(ROOT), str(template), cwd=temp)
    patch = temp / "uncommitted.patch"
    run("git", "diff", "--binary", f"--output={patch}", "HEAD", cwd=ROOT)
    if patch.stat().st_size:
        run("git", "apply", "--whitespace=nowarn", str(patch), cwd=template)
        commit(template, "Uncommitted changes")
    return template


def check_single(template: Path, temp: Path) -> Path:
    folder = temp / "single"
    folder.mkdir()
    generate(template, folder, "SingleSolution", "Billing", "Orders")
    root = folder / "Billing"

    assert run("git", "rev-list", "--count", "HEAD", cwd=root) == "1"
    assert run("git", "status", "--porcelain", cwd=root) == ""
    assert workflows(root) == ["ci.yml", "docs.yml", "release.yml", "update-template.yml"]
    assert "'v*'" in (root / ".github/workflows/release.yml").read_text(encoding="utf-8")
    assert "paths:" not in (root / ".github/workflows/ci.yml").read_text(encoding="utf-8")
    return root


def check_mono(template: Path, temp: Path) -> Path:
    root = temp / "mono"
    root.mkdir()
    run("git", "init", "-q", "-b", "main", cwd=root)
    (root / "README.md").write_text("client\n", encoding="utf-8")
    commit(root, "Start")
    (root / "README.md").write_text("client, edited\n", encoding="utf-8")

    generate(template, root, "MonoRepo", "Billing", "Orders")
    assert run("git", "rev-list", "--count", "HEAD", cwd=root) == "1", "the template must not commit"
    assert run("git", "diff", "--cached", "--name-only", cwd=root) == "", "the template must not stage"
    commit(root, "Add Billing")

    # A solution can sit deeper in the repository.
    (root / "apps").mkdir()
    generate(template, root / "apps", "MonoRepo", "Shipping", "Parcels")
    commit(root, "Add Shipping")

    kinds = ("ci", "release", "update-template")
    assert workflows(root) == sorted(["docs.yml"] + [f"{s}-{k}.yml" for s in ("billing", "shipping") for k in kinds])
    assert not (root / "Billing" / ".github").exists()
    ci = (root / ".github/workflows/shipping-ci.yml").read_text(encoding="utf-8")
    assert '- "apps/Shipping/**"' in ci and "working-directory: apps/Shipping" in ci
    assert "'shipping/v*'" in (root / ".github/workflows/shipping-release.yml").read_text(encoding="utf-8")

    # Each solution counts only its own commits.
    billing, shipping = version(root / "Billing"), version(root / "apps" / "Shipping")
    (root / "Billing" / "note.txt").write_text("change\n", encoding="utf-8")
    commit(root, "Change Billing")
    assert version(root / "Billing") != billing
    assert version(root / "apps" / "Shipping") == shipping

    # A workflow that the client wrote is never overwritten.
    own = root / ".github/workflows/payments-ci.yml"
    own.write_text("name: own\n", encoding="utf-8")
    generate(template, root, "MonoRepo", "Payments", "Invoices", fails=True)
    assert own.read_text(encoding="utf-8") == "name: own\n"
    assert not (root / "Payments").exists()
    assert workflows(root) == sorted(["docs.yml", "payments-ci.yml"] + [f"{s}-{k}.yml" for s in ("billing", "shipping") for k in kinds])
    own.unlink()
    return root


def check_update(template: Path, root: Path, solution: Path, prefix: str) -> None:
    tool = str(template / "tools" / "update_solution.py")

    # The client changed the start of a file, and the template changes its end.
    edit(solution / "README.md", "## Run it", "## Run this")
    edit(solution / "CLAUDE.md", "# Billing", "# Client title")
    commit(root, "Client changes")
    output = run(sys.executable, tool, str(solution), cwd=root)

    readme = (solution / "README.md").read_text(encoding="utf-8")
    assert "## Run this" in readme and "Added by the template." in readme
    assert "# changed by the template" in (root / f".github/workflows/{prefix}ci.yml").read_text(encoding="utf-8")
    # Both changed the title, so this one is a conflict.
    assert "CLAUDE.md" in output and "<<<<<<<" in (solution / "CLAUDE.md").read_text(encoding="utf-8")

    head = run("git", "rev-parse", "HEAD", cwd=template)
    assert json.loads((solution / ".cookiecutter.json").read_text(encoding="utf-8"))["commit"] == head
    commit(root, "Update from template")
    assert run(sys.executable, tool, str(solution), cwd=root) == "Already up to date."


def change_template(template: Path) -> None:
    area = template / "{{cookiecutter.area_name}}"
    with (area / "README.md").open("a", encoding="utf-8") as file:
        file.write("\nAdded by the template.\n")
    with (area / ".github/workflows/ci.yml").open("a", encoding="utf-8") as file:
        file.write("# changed by the template\n")
    edit(area / "CLAUDE.md", "# {{cookiecutter.area_name}}", "# About {{cookiecutter.area_name}}")
    commit(template, "Change the template")


def main() -> None:
    with tempfile.TemporaryDirectory(ignore_cleanup_errors=True) as name:
        temp = Path(name).resolve()
        template = copy_template(temp)
        single = check_single(template, temp)
        print("PASS   single solution", flush=True)
        mono = check_mono(template, temp)
        print("PASS   mono-repo with two solutions", flush=True)
        change_template(template)
        check_update(template, single, single, "")
        print("PASS   update of a single solution", flush=True)
        check_update(template, mono, mono / "Billing", "billing-")
        print("PASS   update of one solution in a mono-repo", flush=True)


if __name__ == "__main__":
    main()
