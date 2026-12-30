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
| `repo_model` | `SingleSolution` or `MonoRepo`. See below | `SingleSolution` |
| `company_name` | First part of every namespace, such as `Acme` | |
| `area_name` | Name of the solution and its folder, such as `Billing` | |
| `domain_name` | The first domain, a plural noun such as `Orders` | |
| `entity_name` | What one of them is called | `domain_name` without the final "s" |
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

## One solution or many

| | `SingleSolution` | `MonoRepo` |
| --- | --- | --- |
| Where to run it | In the folder that will hold the new repository | In the client's repository |
| Git | Creates the repository and the first commit | Stages and commits nothing |
| Workflows | Run on every change | One set per solution, run only when its folder changes |
| Release tag | `v1.2.3` | `billing/v1.2.3` |
| Version number, `1.0.x` | Counts every commit | Counts the commits that touch the solution folder |
| Documentation | One site | One site, with a section per solution |

To add another solution to a mono-repo, run the template again in the same repository. If you require a status check in a mono-repo, remember that GitHub leaves it pending when the workflow is skipped by its paths.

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

## Workflows

| Workflow | What it does |
| --- | --- |
| CI | Builds, checks the formatting and runs the tests |
| Release | Started by hand on `main`. Tags the commit and creates a GitHub release |
| Docs | Builds the documentation. Publishes it only after you set the repository variable `PUBLISH_DOCS` to `true` |
| Template Update | Each month, opens a pull request with the changes made to this template |

Template Update needs two settings in the client's repository:

- Under Settings > Actions > General, allow GitHub Actions to create pull requests.
- Add the secret `TEMPLATE_UPDATE_TOKEN`, a token that may write contents, pull requests and workflows. Without it, an update that changes a workflow file fails. CI on the pull request also waits until someone approves the run.

You can also update a solution on your machine: `python tools/update_solution.py path/to/Billing`.

## Change the template

`tests/check_variants.py` generates the template with each option set. It then builds the result, checks its formatting, runs its tests and builds its documentation site. The tests need Docker, and the site needs Node 22.23.4 or later. `tests/check_repo_models.py` checks both repository models, the version numbers and template updates. A pull request runs both checks.

```
python tests/check_variants.py            # every variant
python tests/check_variants.py postgres   # one variant
```
