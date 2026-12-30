"""Stop before anything is generated when an answer cannot work."""

import re
import sys

NAMES = {
    "company_name": "{{ cookiecutter.company_name }}",
    "area_name": "{{ cookiecutter.area_name }}",
    "domain_name": "{{ cookiecutter.domain_name }}",
    "entity_name": "{{ cookiecutter.entity_name }}",
}
RESERVED = {"Hosting", "Migrations", "LocalHost", "Architecture"}

errors = [
    f"{key} must be a PascalCase name such as Billing, not '{value}'."
    for key, value in NAMES.items()
    if not re.fullmatch(r"[A-Z][A-Za-z0-9]*", value)
]

if not re.fullmatch(r"[a-z][a-z0-9_]*", "{{ cookiecutter.database_name }}"):
    errors.append("database_name must be lowercase letters, digits and underscores.")
if NAMES["domain_name"] in RESERVED:
    errors.append(f"domain_name cannot be {NAMES['domain_name']}: the template has a project with that name.")
if NAMES["entity_name"] in (NAMES["domain_name"], NAMES["area_name"], NAMES["company_name"]):
    errors.append("entity_name must differ from the company, solution and domain names.")
if NAMES["domain_name"] == NAMES["area_name"]:
    errors.append("domain_name must differ from area_name.")
if NAMES["entity_name"] in {"Command", "Context", "Result", "Input", "Task", "Program", "Startup", "Guid"}:
    errors.append(f"entity_name cannot be {NAMES['entity_name']}: the generated code uses that name.")
if {{ cookiecutter.include_azure_application_insights }} and not {{ cookiecutter.include_opentelemetry }}:
    errors.append("include_azure_application_insights needs include_opentelemetry.")

if errors:
    print("\n".join(f"ERROR: {error}" for error in errors), file=sys.stderr)
    sys.exit(1)
