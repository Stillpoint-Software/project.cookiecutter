using Microsoft.AspNetCore.Http;

namespace {{cookiecutter.company_name}}.{{cookiecutter.area_name}}.Hosting.Health;

/// <summary>The health endpoints. Logging and tracing use the same list to skip probe traffic.</summary>
public static class HealthPaths
{
    /// <summary>Every check, with details. For people and monitoring, not for probes.</summary>
    public const string Details = "/healthcheck";

    /// <summary>Whether a load balancer may send traffic here.</summary>
    public const string Health = "/health";

    /// <summary>The same answer as <see cref="Health"/>, for a readiness probe.</summary>
    public const string Ready = "/ready";

    /// <summary>Whether the app started with working dependencies.</summary>
    public const string Startup = "/startup";

    /// <summary>Whether the process responds. A failure means: restart it.</summary>
    public const string Alive = "/alive";

    private static readonly HashSet<string> All = new( StringComparer.OrdinalIgnoreCase )
    {
        Details, Health, Ready, Startup, Alive
    };

    public static bool Contains( PathString path ) => path.HasValue && All.Contains( path.Value );
}
