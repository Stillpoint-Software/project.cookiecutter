# project.cookiecutter

A [Cookiecutter](https://cookiecutter.readthedocs.io) template for a client project: a .NET 10 solution with one working domain, an API, migrations, tests, and a local host that starts everything.

## Create a project

You need Python with Cookiecutter 2.7 or later, the .NET 10 SDK, and Docker.

```
cookiecutter gh:Stillpoint-Software/project.cookiecutter
cd Billing
dotnet run --project LocalHost
```

The first run may ask you to trust the ASP.NET Core development certificate.

## Questions

| Prompt | Meaning | Default |
| --- | --- | --- |
| `company_name` | First part of every namespace, such as `Acme` | |
| `area_name` | Name of the solution and its folder, such as `Billing` | |
| `domain_name` | The first domain, a plural noun such as `Orders` | |
| `entity_name` | What one of them is called | `domain_name` without the final "s" |
| `github_organization` | Who will own the repository | |
| `database` | `PostgreSql` or `MongoDb` | `PostgreSql` |
| `include_openapi` | OpenAPI document and Swagger UI | yes |
| `include_opentelemetry` | OpenTelemetry traces, metrics and logs | yes |
| `include_docs` | Documentation site, built with Starlight | yes |
| `include_oauth` | The API accepts only requests with a valid access token | no |
| `include_azure_key_vault` | Read secrets from Azure Key Vault | no |
| `include_azure_storage` | Azure Blob Storage, with an emulator on your machine | no |
| `include_azure_application_insights` | Send telemetry to Application Insights. Needs OpenTelemetry | no |
| `include_audit` | Record each change, who made it and when | no |
| `license` | `None` or `MIT` | `None` |
| `database_name` | Name of the database | `area_name` in lowercase |

No prompt asks for a secret or an address. The generated README lists the settings that each option reads.

## What you get

```
Billing/
  LocalHost/                    starts everything on your machine, with Aspire
  src/
    Hosting/                    logging, health checks, telemetry
    Migrations/                 runs once, before the APIs start
    Orders/                     commands, validators, interfaces
    Orders.Persistence/         the database code
    Orders.Api/                 HTTP endpoints
  docs/
    site/                       the documentation, in Markdown
    starlight/                  turns docs/site into a website
  tests/
    Architecture.Tests/         checks the references between projects
    Orders.Tests/
    Orders.Api.Tests/
    Orders.Persistence.Integration.Tests/
```

The domain is built from [Hyperbee.Pipeline](https://github.com/Stillpoint-Software/hyperbee.pipeline) commands, and the schema from [Hyperbee.Migrations](https://github.com/Stillpoint-Software/hyperbee.migrations).

## Change the template

`tests/check_variants.py` generates the template with each option set. It then builds the result, checks its formatting, runs its tests and builds its documentation site. The tests need Docker, and the site needs Node 22.23.4 or later. A pull request runs the same check.

```
python tests/check_variants.py            # every variant
python tests/check_variants.py postgres   # one variant
```
