#!/usr/bin/env python
"""Generate the template with each option set, then build, format-check and test the result.

The tests need Docker, and the documentation site needs Node.

Usage:
    python tests/check_variants.py                 # every variant
    python tests/check_variants.py postgres mongo  # named variants
    python tests/check_variants.py --list          # variant names as JSON
"""

from __future__ import annotations

import argparse
import json
import os
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path

TEMPLATE = Path(__file__).resolve().parent.parent

ALL = {
    "include_oauth": True,
    "include_azure_key_vault": True,
    "include_azure_storage": True,
    "include_azure_application_insights": True,
    "include_audit": True,
}

VARIANTS: dict[str, dict] = {
    "postgres": {"database": "PostgreSql"},
    "mongo": {"database": "MongoDb"},
    "oauth": {"include_oauth": True},
    "key-vault": {"include_azure_key_vault": True},
    "storage": {"include_azure_storage": True},
    "app-insights": {"include_azure_application_insights": True},
    # "User" and "Event" also mean something in the generated code or in C#.
    "audit": {"include_audit": True, "domain_name": "Users"},
    "postgres-all": {"database": "PostgreSql", **ALL},
    "mongo-all": {"database": "MongoDb", **ALL},
    # Every option off, and a company name that sorts after the packages.
    "minimal": {
        "company_name": "Zenith",
        "domain_name": "Events",
        "include_openapi": False,
        "include_opentelemetry": False,
        "include_docs": False,
    },
}

STEPS = {
    "build": ["dotnet", "build", "Billing.slnx", "--nologo", "-v", "q", "-nodeReuse:false"],
    "format": ["dotnet", "format", "Billing.slnx", "--verify-no-changes", "--no-restore"],
    "test": ["dotnet", "test", "Billing.slnx", "--no-build", "--nologo"],
}


def run(args: list[str], cwd: Path) -> tuple[int, str]:
    # CI stops the template from creating a repository.
    env = {**os.environ, "CI": "true", "PYTHONUTF8": "1"}
    done = subprocess.run(
        args, cwd=cwd, env=env, text=True, encoding="utf-8", errors="replace",
        stdout=subprocess.PIPE, stderr=subprocess.STDOUT,
    )
    return done.returncode, done.stdout


def errors_in(output: str) -> list[str]:
    lines = {line.strip() for line in output.splitlines() if ": error " in line or line.lstrip().startswith("Failed ")}
    return sorted(lines)[:10] or output.splitlines()[-15:]


def check(name: str, root: Path) -> tuple[str | None, str]:
    """Return the failed step, or None, with that step's output."""
    out = root / name
    out.mkdir()
    options = {
        "company_name": "Acme",
        "area_name": "Billing",
        "domain_name": "Orders",
        **VARIANTS[name],
    }
    code, output = run(
        [sys.executable, "-m", "cookiecutter", str(TEMPLATE), "--no-input", "-o", str(out)]
        + [f"{key}={value}" for key, value in options.items()],
        root,
    )
    if code:
        return "generate", output
    for step, command in STEPS.items():
        code, output = run(command, out / "Billing")
        if code:
            return step, output
    docs = out / "Billing" / "docs" / "starlight"
    if docs.exists():
        npm = shutil.which("npm") or "npm"
        for step, command in {"docs install": [npm, "ci", "--no-audit", "--no-fund"], "docs build": [npm, "run", "build"]}.items():
            code, output = run(command, docs)
            if code:
                return step, output
    return None, output


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("names", nargs="*")
    parser.add_argument("--list", action="store_true")
    args = parser.parse_args()

    if args.list:
        print(json.dumps(list(VARIANTS)))
        return 0

    unknown = set(args.names) - set(VARIANTS)
    if unknown:
        parser.error(f"unknown variants: {', '.join(sorted(unknown))}")

    bad = 0
    with tempfile.TemporaryDirectory(ignore_cleanup_errors=True) as tmp:
        for name in args.names or VARIANTS:
            failed_step, output = check(name, Path(tmp))
            if failed_step:
                bad += 1
                print(f"FAIL   {name}: {failed_step}", flush=True)
                print("\n".join(f"       {line}" for line in errors_in(output)), flush=True)
            else:
                print(f"PASS   {name}", flush=True)
    return 1 if bad else 0


if __name__ == "__main__":
    raise SystemExit(main())
