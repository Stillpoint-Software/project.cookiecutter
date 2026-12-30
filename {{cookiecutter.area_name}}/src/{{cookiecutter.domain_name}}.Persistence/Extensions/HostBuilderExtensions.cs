{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
using {{ns}}.Hosting.Health;
using {{ns}}.{{d}}.Abstractions;
using Microsoft.Extensions.DependencyInjection;
{%- if cookiecutter.include_audit %}
using Microsoft.Extensions.DependencyInjection.Extensions;
{%- endif %}
using Microsoft.Extensions.Hosting;
{%- if cookiecutter.database == "PostgreSql" %}
using Microsoft.Extensions.Diagnostics.HealthChecks;
{%- else %}
using MongoDB.Driver;
{%- endif %}

namespace {{ns}}.{{d}}.Persistence.Extensions;

public static class HostBuilderExtensions
{
    /// <summary>Adds the {{d}} repository and a startup check of its database.
{%- if cookiecutter.include_audit %} Needs an ICurrentUser.{% endif %}</summary>
    public static IHostApplicationBuilder Add{{d}}Persistence( this IHostApplicationBuilder builder, string connectionName )
    {
{%- if cookiecutter.database == "PostgreSql" %}
        // Aspire's own check has no tag, so it would only show on the details page.
        builder.AddNpgsqlDbContext<{{d}}DbContext>( connectionName, settings => settings.DisableHealthChecks = true );
        builder.Services.AddHealthChecks()
            .AddDbContextCheck<{{d}}DbContext>( "{{d|lower}}-database", HealthStatus.Unhealthy, [HealthTags.Startup] );

        builder.Services.AddScoped<I{{e}}Repository, {{e}}Repository>();
{%- else %}
        MongoMappings.Register();

        // Aspire's own check has no tag, so it would only show on the details page.
        builder.AddMongoDBClient( connectionName, settings => settings.DisableHealthChecks = true );
        builder.Services.AddHealthChecks()
            // Without this factory, Lamar gives the check a client for localhost:27017.
            .AddMongoDb( provider => provider.GetRequiredService<IMongoDatabase>(), name: "{{d|lower}}-database", tags: [HealthTags.Startup] );

        builder.Services.AddSingleton<I{{e}}Repository, {{e}}Repository>();
{%- endif %}
{%- if cookiecutter.include_audit %}
        builder.Services.TryAddSingleton( TimeProvider.System );
{%- endif %}

        return builder;
    }
}
