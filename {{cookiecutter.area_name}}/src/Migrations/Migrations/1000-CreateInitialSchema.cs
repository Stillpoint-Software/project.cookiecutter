{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
using Hyperbee.Migrations;
{%- if cookiecutter.database == "PostgreSql" %}
using Hyperbee.Migrations.Providers.Postgres.Resources;
{%- else %}
using MongoDB.Driver;
{%- endif %}

namespace {{ns}}.Migrations.Migrations;

[Migration( 1000 )]
{%- if cookiecutter.database == "PostgreSql" %}
public class CreateInitialSchema( PostgresResourceRunner<CreateInitialSchema> resources ) : Migration
{
    // Runs every .sql file in Resources/1000-CreateInitialSchema.
    public override Task UpAsync( CancellationToken cancellationToken = default ) =>
        resources.AllSqlFromAsync( cancellationToken );
}
{%- else %}
public class CreateInitialSchema( IMongoClient client ) : Migration
{
    public override async Task UpAsync( CancellationToken cancellationToken = default )
    {
        var database = client.GetDatabase( "{{db}}" );
        await database.CreateCollectionAsync( "{{e|lower}}", options: null, cancellationToken );
{%- if cookiecutter.include_audit %}
        await database.CreateCollectionAsync( "{{e|lower}}_audit", options: null, cancellationToken );
{%- endif %}
    }
}
{%- endif %}
