namespace {{cookiecutter.company_name}}.{{cookiecutter.area_name}}.Hosting.Health;

/// <summary>Decides which probe a health check answers to.</summary>
/// <remarks>
/// Give a check of a shared dependency, such as the database, only <see cref="Startup"/>.
/// Under <see cref="Live"/> or <see cref="Ready"/>, one database outage would restart every
/// instance or take them all out of rotation at once.
/// </remarks>
public static class HealthTags
{
    public const string Live = "live";
    public const string Ready = "ready";
    public const string Startup = "startup";
}
