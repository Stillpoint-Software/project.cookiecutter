using {{cookiecutter.company_name}}.{{cookiecutter.area_name}}.Hosting.Health;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Events;

namespace {{cookiecutter.company_name}}.{{cookiecutter.area_name}}.Hosting.Logging;

public static class LoggingExtensions
{
    /// <summary>Logs to the console until the host's own logging takes over.</summary>
    public static void UseBootstrapLogger() =>
        Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateBootstrapLogger();

    internal static void AddDefaultLogging( this IHostApplicationBuilder builder )
    {
        builder.Logging.ClearProviders();

        // writeToProviders passes each event on to the providers added later, such as OpenTelemetry.
        builder.Services.AddSerilog(
            logger => logger
                .MinimumLevel.Override( "Microsoft.AspNetCore", LogEventLevel.Warning )
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .ReadFrom.Configuration( builder.Configuration ),
            writeToProviders: true );
    }

    /// <summary>Writes one line per request. Successful health probes are left out.</summary>
    public static IApplicationBuilder UseRequestLogging( this IApplicationBuilder app ) =>
        app.UseSerilogRequestLogging( options => options.GetLevel = GetLevel );

    private static LogEventLevel GetLevel( HttpContext context, double milliseconds, Exception? exception )
    {
        if ( exception is not null || context.Response.StatusCode >= 500 )
            return LogEventLevel.Error;

        if ( context.Response.StatusCode >= 400 )
            return LogEventLevel.Warning;

        return HealthPaths.Contains( context.Request.Path ) ? LogEventLevel.Verbose : LogEventLevel.Information;
    }
}
