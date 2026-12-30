using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;

namespace {{cookiecutter.company_name}}.{{cookiecutter.area_name}}.Hosting.Health;

public static class HealthExtensions
{
    private static readonly TimeSpan CheckTimeout = TimeSpan.FromSeconds( 5 );

    internal static void AddDefaultHealthChecks( this IHostApplicationBuilder builder )
    {
        builder.Services.AddHealthChecks()
            .AddCheck( "self", () => HealthCheckResult.Healthy(), [HealthTags.Live] )
            .AddCheck<ShutdownHealthCheck>( "shutdown", tags: [HealthTags.Ready] );

        // Database clients retry for much longer than a probe waits.
        builder.Services.PostConfigure<HealthCheckServiceOptions>( options =>
        {
            foreach ( var check in options.Registrations.Where( x => x.Timeout == Timeout.InfiniteTimeSpan ) )
                check.Timeout = CheckTimeout;
        } );
    }

    /// <summary>Maps the health endpoints in every environment, without authentication.</summary>
    public static WebApplication MapHealthEndpoints( this WebApplication app )
    {
        app.MapHealthChecks( HealthPaths.Details, new HealthCheckOptions { ResponseWriter = WriteDetailsAsync } )
            .AllowAnonymous();

        app.MapHealthChecks( HealthPaths.Alive, Only( HealthTags.Live ) ).AllowAnonymous();
        app.MapHealthChecks( HealthPaths.Health, Only( HealthTags.Ready ) ).AllowAnonymous();
        app.MapHealthChecks( HealthPaths.Ready, Only( HealthTags.Ready ) ).AllowAnonymous();

        // A degraded dependency is not proven to work yet, so it does not count as started.
        var startup = Only( HealthTags.Startup );
        startup.ResultStatusCodes[HealthStatus.Degraded] = StatusCodes.Status503ServiceUnavailable;
        app.MapHealthChecks( HealthPaths.Startup, startup ).AllowAnonymous();

        return app;
    }

    private static HealthCheckOptions Only( string tag ) => new() { Predicate = check => check.Tags.Contains( tag ) };

    // The endpoint is anonymous, so exceptions stay in the logs.
    private static Task WriteDetailsAsync( HttpContext context, HealthReport report ) =>
        context.Response.WriteAsJsonAsync( new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select( entry => new
            {
                name = entry.Key,
                status = entry.Value.Status.ToString(),
                milliseconds = entry.Value.Duration.TotalMilliseconds
            } )
        } );

    /// <summary>Takes the instance out of rotation as soon as it starts to shut down.</summary>
    private sealed class ShutdownHealthCheck( IHostApplicationLifetime lifetime ) : IHealthCheck
    {
        public Task<HealthCheckResult> CheckHealthAsync( HealthCheckContext context, CancellationToken cancellationToken = default ) =>
            Task.FromResult( lifetime.ApplicationStopping.IsCancellationRequested
                ? HealthCheckResult.Unhealthy( "Shutting down" )
                : HealthCheckResult.Healthy() );
    }
}
