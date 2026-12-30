#!/usr/bin/env python
"""Generate the template with each option set, then build the result.

Usage:
    python tests/check_variants.py                 # every variant
    python tests/check_variants.py postgres oauth  # named variants
    python tests/check_variants.py --list          # variant names as JSON

A variant in KNOWN_FAILURES must fail. If it starts to pass, this script
fails until the variant is removed from that list.
"""

from __future__ import annotations

import argparse
import json
import os
import subprocess
import sys
import tempfile
from pathlib import Path

TEMPLATE = Path(__file__).resolve().parent.parent

AZURE = {
    "include_azure_key_vault": True,
    "include_azure_storage": True,
    "include_azure_application_insights": True,
}

VARIANTS: dict[str, dict] = {
    "postgres": {"database": "PostgreSql"},
    "mongo": {"database": "MongoDb"},
    "azure": {"database": "PostgreSql", **AZURE},
    "oauth": {"database": "PostgreSql", "include_oauth": True},
    "audit": {"database": "PostgreSql", "include_audit": True},
    "postgres-all": {
        "database": "PostgreSql",
        "include_oauth": True,
        "include_audit": True,
        **AZURE,
    },
    "mongo-all": {
        "database": "MongoDb",
        "include_oauth": True,
        "include_audit": True,
        **AZURE,
    },
}

# Core and Data.Abstractions each need the other when these options are on.
KNOWN_FAILURES: set[str] = {"oauth", "audit", "postgres-all", "mongo-all"}


def run(args: list[str], cwd: Path) -> tuple[int, str]:
    # CI=true stops the post-generation hook from setting user secrets or committing.
    env = {**os.environ, "CI": "true", "PYTHONUTF8": "1"}
    done = subprocess.run(
        args, cwd=cwd, env=env, text=True, encoding="utf-8", errors="replace",
        stdout=subprocess.PIPE, stderr=subprocess.STDOUT,
    )
    return done.returncode, done.stdout


def errors_in(output: str) -> list[str]:
    lines = {line.strip() for line in output.splitlines() if ": error " in line}
    return sorted(lines)[:10] or output.splitlines()[-15:]


def check(name: str, root: Path) -> tuple[str | None, str]:
    """Return the failed step, or None, with that step's output."""
    out = root / name
    out.mkdir()
    options = {"assembly_name": "Acme", "github_organization": "acme", **VARIANTS[name]}
    code, output = run(
        [sys.executable, "-m", "cookiecutter", str(TEMPLATE), "--no-input", "-o", str(out)]
        + [f"{key}={value}" for key, value in options.items()],
        root,
    )
    if code:
        return "generate", output
    code, output = run(["dotnet", "build", "Acme.slnx", "--nologo", "-v", "q", "-nodeReuse:false"], out / "Acme")
    return ("build" if code else None), output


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
            known = name in KNOWN_FAILURES
            # Only a build failure is excused: a known failure must still generate.
            if failed_step == "build" and known:
                print(f"KNOWN  {name}: does not build", flush=True)
            elif failed_step:
                bad += 1
                print(f"FAIL   {name}: {failed_step}", flush=True)
                print("\n".join(f"       {line}" for line in errors_in(output)), flush=True)
            elif known:
                bad += 1
                print(f"FAIL   {name}: passes now, remove it from KNOWN_FAILURES", flush=True)
            else:
                print(f"PASS   {name}", flush=True)
    return 1 if bad else 0


if __name__ == "__main__":
    raise SystemExit(main())
