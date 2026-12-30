{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{% if cookiecutter.include_opentelemetry %}using {{ns}}.Hosting.Configuration;
{% endif -%}
using {{ns}}.Hosting.Health;
using {{ns}}.Hosting.Logging;
using Lamar.Microsoft.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace {{ns}}.Hosting;

/// <summary>The setup that every host in this solution shares.</summary>
public static class HostingExtensions
{
    /// <summary>
    /// Adds logging, health checks, service discovery and HTTP resilience
    /// {%- if cookiecutter.include_opentelemetry %}, with OpenTelemetry{% endif %}.
    /// Web hosts also get Lamar as their container.
    /// </summary>
    public static TBuilder AddServiceDefaults<TBuilder>( this TBuilder builder )
        where TBuilder : IHostApplicationBuilder
    {
        if ( builder is WebApplicationBuilder web )
            web.Host.UseLamar();

        // Logging goes first: it clears the providers that the host added.
        builder.AddDefaultLogging();
{%- if cookiecutter.include_opentelemetry %}
        builder.AddDefaultTelemetry();
{%- endif %}
        builder.AddDefaultHealthChecks();

        builder.Services.AddServiceDiscovery();
        builder.Services.ConfigureHttpClientDefaults( http =>
        {
            http.AddStandardResilienceHandler();
            http.AddServiceDiscovery();
        } );

        return builder;
    }
}
