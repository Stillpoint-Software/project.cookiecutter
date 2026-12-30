#!/usr/bin/env python
"""Bring the template's changes into a generated solution.

Usage, with a clean working tree:
    python tools/update_solution.py path/to/solution

The solution's .cookiecutter.json names the template commit it came from. This script
generates that version and the current one with the same answers, and applies the difference
to the solution. Your own changes stay. Where both changed the same lines, you get normal
conflict markers.
"""

from __future__ import annotations

import json
import os
import shutil
import stat
import subprocess
import sys
import tempfile
from pathlib import Path

TEMPLATE = Path(__file__).resolve().parent.parent
GIT_SETTINGS = {
    "user.name": "template",
    "user.email": "template@localhost",
    "core.autocrlf": "input",
    "core.safecrlf": "false",
}


def git(*args: str, cwd: Path, check: bool = True) -> str:
    done = subprocess.run(["git", *args], cwd=cwd, capture_output=True, text=True, encoding="utf-8")
    if check and done.returncode:
        sys.exit(f"git {' '.join(args)} failed:\n{done.stderr}")
    return done.stdout.strip()


def remove(path: Path) -> None:
    def make_writable(function, name, _):
        os.chmod(name, stat.S_IWRITE)
        function(name)

    shutil.rmtree(path, onerror=make_writable)


def generate(commit: str, answers: dict, location: Path, tree: Path, temp: Path) -> None:
    """Fill tree with the files that this template commit generates, laid out as in the client's repository."""
    template = temp / "template"
    git("worktree", "add", "--quiet", "--detach", str(template), commit, cwd=TEMPLATE)
    try:
        known = json.loads((template / "cookiecutter.json").read_text(encoding="utf-8"))
        mono = answers["repo_model"] == "MonoRepo"
        parent = tree / location.parent if mono else temp / "single"
        parent.mkdir(parents=True, exist_ok=True)
        done = subprocess.run(
            [sys.executable, "-m", "cookiecutter", str(template), "--no-input", "-o", str(parent)]
            + [f"{key}={value}" for key, value in answers.items() if key in known],
            # CI stops the template from creating a repository.
            env={**os.environ, "CI": "true", "PYTHONUTF8": "1"},
            capture_output=True, text=True, encoding="utf-8",
        )
        if done.returncode:
            sys.exit(f"Could not generate {commit}:\n{done.stdout}{done.stderr}")
        if not mono:
            shutil.copytree(parent / answers["area_name"], tree, dirs_exist_ok=True)
            remove(parent)
    finally:
        git("worktree", "remove", "--force", str(template), cwd=TEMPLATE)


def main() -> None:
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    solution = Path(sys.argv[1]).resolve()
    settings = json.loads((solution / ".cookiecutter.json").read_text(encoding="utf-8"))
    root = Path(git("rev-parse", "--show-toplevel", cwd=solution)).resolve()
    if git("status", "--porcelain", cwd=root):
        sys.exit("Commit or stash your changes first.")

    old, new = settings["commit"], git("rev-parse", "HEAD", cwd=TEMPLATE)
    if old == new:
        print("Already up to date.")
        return

    # Put both versions in one repository, so that git can compare and merge them.
    temp = Path(tempfile.mkdtemp())
    try:
        tree = temp / "tree"
        tree.mkdir()
        git("init", "--quiet", cwd=tree)
        for key, value in GIT_SETTINGS.items():
            git("config", key, value, cwd=tree)
        for commit in (old, new):
            for item in tree.iterdir():
                if item.name != ".git":
                    remove(item) if item.is_dir() else item.unlink()
            generate(commit, settings["answers"], solution.relative_to(root), tree, temp)
            git("add", "-A", cwd=tree)
            git("commit", "--quiet", "--allow-empty", "-m", commit, cwd=tree)
        patch = temp / "changes.patch"
        git("diff", "--binary", f"--output={patch}", "HEAD~1", "HEAD", cwd=tree)

        # A three-way merge needs the template's files in the client's repository.
        git("fetch", "--quiet", "--depth=2", tree.as_uri(), "HEAD", cwd=root)
        git("apply", "--3way", "--whitespace=nowarn", str(patch), cwd=root, check=False)
        if not git("status", "--porcelain", cwd=root):
            sys.exit("The template's changes could not be applied.")
        conflicts = git("diff", "--name-only", "--diff-filter=U", cwd=root).splitlines()
    finally:
        remove(temp)

    print(f"Template changes from {old[:7]} to {new[:7]}.")
    if conflicts:
        print("\nThese files have conflict markers to resolve:\n")
        print("\n".join(f"- `{name}`" for name in conflicts))


if __name__ == "__main__":
    main()
