{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
---
title: Add a command
description: "How to add an operation to the {{d}} domain, from the interface to the endpoint."
parent: Guides
nav_order: 1
---
# Add a command

Use `Update{{e}}Command` as the example. Each step names the file to copy.

1. **Declare it.** Add an input record and an interface, as in `src/{{d}}/Abstractions/Commands/IUpdate{{e}}Command.cs`.
2. **Validate the input.** Add a validator, as in `src/{{d}}/Validators/Update{{e}}InputValidator.cs`. A command that calls `ValidateAsync()` without one always fails.
3. **Write it.** Add the command, as in `src/{{d}}/Commands/Update{{e}}Command.cs`. Startup finds it by its interface.
4. **Expose it.** Add an endpoint in `src/{{d}}.Api/Endpoints/{{e}}Endpoints.cs`.
5. **Test it.** Add a command test, as in `tests/{{d}}.Tests/Update{{e}}CommandTests.cs`, and an endpoint test.
{%- if cookiecutter.include_openapi %}
6. **Update the API description.** Run `dotnet build src/{{d}}.Api -p:GenerateOpenApi=true`, and commit the change in `docs/api`.
{%- endif %}
