{%- set d = cookiecutter.domain_name -%}
---
title: Add a domain
description: "How to add a second domain beside {{d}}, with its own storage and API."
parent: Guides
nav_order: 2
---
# Add a domain

This example adds a domain named `Payments`.

1. **Create the projects.** Add `src/Payments` and the facets it needs, such as `src/Payments.Persistence` and `src/Payments.Api`. Copy the project files from `{{d}}`. `Directory.Build.props` adds the `{{cookiecutter.company_name}}.{{cookiecutter.area_name}}` prefix.
2. **Add them to the solution.** Run `dotnet sln add` for each project.
3. **Add its tables.** Add a migration with the next number in `src/Migrations`.{% if cookiecutter.database == "PostgreSql" %} Give the domain its own schema.{% endif %}
4. **Start it.** Add the API to `LocalHost/AppHost.cs`, with a port that is still free in its `launchSettings.json`.
5. **Mirror the tests.** Add `tests/Payments.Tests`, and a test project for each facet.

When `Payments` needs something from `{{d}}`, reference the `{{d}}` project and use its interfaces. Never read another domain's tables.
