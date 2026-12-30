{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
<img src="assets/hyperbee.svg" alt="Hyperbee logo" width="96">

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
{%- if cookiecutter.include_oauth %}

## Access tokens

Every endpoint except the health checks needs an access token. For local work, let the SDK issue one and paste it into Swagger UI:

```
dotnet user-jwts create --project src/{{d}}.Api
```

This also saves the matching settings on your machine. In other environments, set these for your identity provider:

| Setting | Value |
| --- | --- |
| `Authentication:Schemes:Bearer:Authority` | Address of the identity provider |
| `Authentication:Schemes:Bearer:ValidAudiences:0` | Audience that the provider puts in tokens for this API |
{%- endif %}
{%- if cookiecutter.include_azure_key_vault or cookiecutter.include_azure_storage or cookiecutter.include_azure_application_insights %}

## Azure

| Setting | Value | On your machine |
| --- | --- | --- |
{%- if cookiecutter.include_azure_key_vault %}
| `ConnectionStrings:key-vault` | Vault address. The app's Azure identity needs to read secrets | Leave it empty, and use `dotnet user-secrets` |
{%- endif %}
{%- if cookiecutter.include_azure_storage %}
| `ConnectionStrings:blobs` | Address of the blob service | `LocalHost` starts an emulator |
{%- endif %}
{%- if cookiecutter.include_azure_application_insights %}
| `APPLICATIONINSIGHTS_CONNECTION_STRING` | Connection string of the Application Insights resource | Leave it empty |
{%- endif %}
{%- endif %}
{%- if cookiecutter.include_audit %}

## Audit trail

`I{{e}}Repository` records each change in {% if cookiecutter.database == "PostgreSql" %}the table `{{d|lower}}.{{e|lower}}_audit`, in the same transaction as the change{% else %}the collection `{{e|lower}}_audit`, right after the change{% endif %}. An entry holds the action, the time, the user and the {{e|lower}} as JSON. {% if cookiecutter.include_oauth %}The user is the `sub` claim of the access token.{% else %}The user stays empty until you add authentication.{% endif %}

The entries are not encrypted. Keep that in mind before you add sensitive fields to `{{e}}`.
{%- endif %}
{%- if cookiecutter.include_docs %}

## Documentation

The documentation is Markdown in `docs/site`. To see it as a website, you need Node 22.23.4 or later:

```
cd docs/starlight
npm ci
npm run dev
```
{%- endif %}
