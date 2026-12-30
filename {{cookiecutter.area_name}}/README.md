{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
# {{cookiecutter.area_name}}

## Run it

You need the .NET 10 SDK and Docker.

```
dotnet run --project LocalHost
```

This starts {% if cookiecutter.database == "PostgreSql" %}PostgreSQL{% else %}MongoDB{% endif %}, runs the migrations, and then starts the API. The console prints the address of the Aspire dashboard.

## Test it

```
dotnet test
dotnet test --filter TestCategory!=Integration   # without Docker
```

## Where things go

| Project | Contains |
| --- | --- |
| `src/{{d}}` | The {{d}} domain: commands, validators and the interfaces it needs |
| `src/{{d}}.Persistence` | The database code behind `I{{e}}Repository` |
| `src/{{d}}.Api` | HTTP endpoints and startup |
| `src/Hosting` | Logging, health checks{% if cookiecutter.include_opentelemetry %}, telemetry{% endif %} and HTTP defaults for every host |
| `src/Migrations` | Database migrations. Runs once, before the APIs start |
| `LocalHost` | Runs everything on your machine |

Two rules keep the domains separate. `tests/Architecture.Tests` checks both.

- A domain never references its own facets, such as `{{d}}.Api` or `{{d}}.Persistence`.
- Projects reference only projects in this solution. Share code with other solutions through NuGet packages.

To add a domain, add a project named after it, and a project for each facet it needs. `Directory.Build.props` adds the `{{cookiecutter.company_name}}.{{cookiecutter.area_name}}` prefix to assemblies and namespaces.

## Health endpoints

| Path | Answers |
| --- | --- |
| `/alive` | Does the process respond? |
| `/ready`, `/health` | May it receive traffic? |
| `/startup` | Did it start with a working database? |
| `/healthcheck` | Every check, with details |
{%- if cookiecutter.include_openapi %}

## API description

In development, Swagger UI is at `/swagger`. After you change an endpoint, update the committed description in `docs/api`:

```
dotnet build src/{{d}}.Api -p:GenerateOpenApi=true
```
{%- endif %}
