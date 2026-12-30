{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
using Microsoft.OpenApi;

namespace {{ns}}.{{d}}.Api.Configuration;

internal static class OpenApiExtensions
{
    public static IServiceCollection AddOpenApiDocument( this IServiceCollection services )
    {
        services.AddEndpointsApiExplorer();

        return services.AddSwaggerGen( options =>
        {
            options.SwaggerDoc( "v1", new OpenApiInfo { Title = "{{cookiecutter.area_name}} {{d}}", Version = "v1" } );
            options.IncludeXmlComments( typeof( OpenApiExtensions ).Assembly );
{%- if cookiecutter.include_oauth %}

            options.AddSecurityDefinition( "Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            } );
            options.AddSecurityRequirement( document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference( "Bearer", document )] = []
            } );
{%- endif %}
        } );
    }
}
