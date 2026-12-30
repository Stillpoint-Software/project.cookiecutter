{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
---
title: Architecture
description: "The projects in {{cookiecutter.area_name}}, the rules between them, and the path of a request."
nav_order: 2
---
# Architecture

Each domain is a project named after it. The code that connects a domain to the outside sits beside it, in one project per facet.

```text
{{d}}.Api  ───────────>  {{d}}  <───────────  {{d}}.Persistence
 HTTP endpoints          commands, validators      database code
                         and interfaces
```

`Hosting` holds what every app shares: logging, health checks{% if cookiecutter.include_opentelemetry %}, telemetry{% endif %} and HTTP defaults.

## Rules

`tests/Architecture.Tests` checks both rules.

- A domain never references its own facets.
- Projects reference only projects in this solution. Code for several solutions belongs in a NuGet package.

## Path of a request

1. The endpoint in `{{d}}.Api` turns the request into the input of a command.
2. The command validates the input, and stops at the first step that fails.
3. The command calls `I{{e}}Repository`, which `{{d}}.Persistence` implements.
4. The endpoint turns the result into a response.

| Result | Response |
| --- | --- |
| Success | 200 or 201 |
| Invalid input | 422, with the errors |
| Not found | 404 |
| Unexpected error | 500, without details |

## Database changes

`Migrations` owns the schema and runs before the APIs start. If a migration fails, the APIs do not start.
