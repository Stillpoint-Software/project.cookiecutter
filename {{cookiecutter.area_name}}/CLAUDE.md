# {{cookiecutter.area_name}}

`README.md` describes the projects and the rules between them.{% if cookiecutter.include_docs %} `docs/site/guides` has the steps for adding a command or a domain.{% endif %}

## Commands

```
dotnet build {{cookiecutter.area_name}}.slnx
dotnet test {{cookiecutter.area_name}}.slnx                                     # needs Docker
dotnet test {{cookiecutter.area_name}}.slnx --filter TestCategory!=Integration  # does not
dotnet format {{cookiecutter.area_name}}.slnx
```

## Rules

- Warnings fail the build. Package versions go in `Directory.Packages.props`, never in a project file.
- Leave the `{{cookiecutter.company_name}}.{{cookiecutter.area_name}}` prefix out of project names. `Directory.Build.props` adds it.
- Business rules go in a command in the domain project, not in an endpoint or a repository.
- `Migrations` owns the schema. Never change a migration that has run outside your machine. Add a new one.
{%- if cookiecutter.include_openapi %}
- After an endpoint changes, run `dotnet build src/{{cookiecutter.domain_name}}.Api -p:GenerateOpenApi=true` and commit `docs/api`.
{%- endif %}
