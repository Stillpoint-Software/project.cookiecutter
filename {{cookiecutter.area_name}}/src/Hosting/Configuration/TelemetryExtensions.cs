using {{cookiecutter.company_name}}.{{cookiecutter.area_name}}.Hosting.Health;
{%- if cookiecutter.include_azure_application_insights %}
using Azure.Monitor.OpenTelemetry.Exporter;
{%- endif %}
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace {{cookiecutter.company_name}}.{{cookiecutter.area_name}}.Hosting.Configuration;

internal static class TelemetryExtensions
{
    // Matches every meter and activity source in this solution.
    private const string SolutionSources = "{{cookiecutter.company_name}}.{{cookiecutter.area_name}}.*";

    public static void AddDefaultTelemetry( this IHostApplicationBuilder builder )
    {
        builder.Logging.AddOpenTelemetry( logging =>
        {
            logging.IncludeFormattedMessage = true;
            logging.IncludeScopes = true;
        } );

        var telemetry = builder.Services.AddOpenTelemetry()
            .WithMetrics( metrics => metrics
                .AddMeter( SolutionSources )
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddRuntimeInstrumentation() )
            .WithTracing( tracing => tracing
                .AddSource( SolutionSources )
                .AddAspNetCoreInstrumentation( options =>
                    options.Filter = context => !HealthPaths.Contains( context.Request.Path ) )
                .AddHttpClientInstrumentation() );

        // LocalHost sets this address. In other environments, set it to your collector.
        if ( !string.IsNullOrWhiteSpace( builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"] ) )
            telemetry.UseOtlpExporter();
{%- if cookiecutter.include_azure_application_insights %}

        if ( builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"] is { Length: > 0 } connectionString )
            telemetry.UseAzureMonitorExporter( options => options.ConnectionString = connectionString );
{%- endif %}
    }
}
