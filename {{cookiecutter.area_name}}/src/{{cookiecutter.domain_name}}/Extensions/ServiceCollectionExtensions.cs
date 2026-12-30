{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
using Hyperbee.Pipeline;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace {{ns}}.{{d}}.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds the {{d}} commands. The host also needs AddPipeline, AddPipelineValidation
    /// and an I{{e}}Repository.
    /// </summary>
    public static IServiceCollection Add{{d}}( this IServiceCollection services )
    {
        services.TryAddSingleton( TimeProvider.System );

        return services.AddPipelineCommands(
            typeof( ServiceCollectionExtensions ).Assembly,
            includeInternalTypes: true );
    }
}
