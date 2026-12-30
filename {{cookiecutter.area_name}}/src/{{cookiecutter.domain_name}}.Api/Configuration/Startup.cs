{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
using {{ns}}.Hosting.Health;
using {{ns}}.Hosting.Logging;
{% if cookiecutter.include_audit %}using {{ns}}.{{d}}.Abstractions;
{% endif %}using {{ns}}.{{d}}.Api.Endpoints;
using {{ns}}.{{d}}.Extensions;
using {{ns}}.{{d}}.Persistence.Extensions;
using {{ns}}.{{d}}.Validators;
using Hyperbee.Pipeline;
using Hyperbee.Pipeline.Validation;
using Hyperbee.Pipeline.Validation.FluentValidation;

namespace {{ns}}.{{d}}.Api.Configuration;

internal static class Startup
{
    public static void ConfigureServices( IHostApplicationBuilder builder )
    {
        var services = builder.Services;

        services.AddProblemDetails();
{%- if cookiecutter.include_openapi %}
        services.AddOpenApiDocument();
{%- endif %}
{%- if cookiecutter.include_oauth %}
        services.AddTokenAuthentication();
{%- endif %}

        services.AddPipeline( includeAllServices: true );
        services.AddPipelineValidation( validation => validation.UseFluentValidation( options =>
            options.ScanAssembly( typeof( Create{{e}}InputValidator ).Assembly, ServiceLifetime.Singleton ) ) );

        services.Add{{d}}();
        builder.Add{{d}}Persistence( "{{db}}" );
{%- if cookiecutter.include_audit %}

        services.AddHttpContextAccessor();
        services.AddSingleton<ICurrentUser, HttpCurrentUser>();
{%- endif %}
{%- if cookiecutter.include_azure_storage %}

        // Inject BlobServiceClient where you need it.
        builder.AddAzureBlobServiceClient( "blobs" );
{%- endif %}
    }

    public static void Configure( WebApplication app )
    {
        app.UseRequestLogging();
        app.UseExceptionHandler();
{%- if cookiecutter.include_openapi %}

        if ( app.Environment.IsDevelopment() )
        {
            app.UseSwagger();
            app.UseSwaggerUI( options => options.SwaggerEndpoint( "v1/swagger.json", "{{d}} v1" ) );
        }
{%- endif %}
{%- if cookiecutter.include_oauth %}

        app.UseAuthentication();
        app.UseAuthorization();
{%- endif %}

        app.MapHealthEndpoints();
        app.Map{{e}}Endpoints();
    }
}
