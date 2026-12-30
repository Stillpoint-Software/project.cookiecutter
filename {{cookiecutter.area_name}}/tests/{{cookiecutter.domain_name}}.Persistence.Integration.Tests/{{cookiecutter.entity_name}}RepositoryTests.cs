{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
using System.Reflection;
using {{ns}}.Hosting;
using {{ns}}.{{d}}.Abstractions;
using {{ns}}.{{d}}.Persistence.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
{%- if cookiecutter.include_audit %}
{%- if cookiecutter.database == "PostgreSql" %}
using Microsoft.EntityFrameworkCore;
{%- else %}
using MongoDB.Driver;
{%- endif %}
{%- endif %}
using Testcontainers.{% if cookiecutter.database == "PostgreSql" %}PostgreSql{% else %}MongoDb{% endif %};

namespace {{ns}}.{{d}}.Persistence.Integration.Tests;

/// <summary>Runs the real migrations and repository against a database container. Needs Docker.</summary>
[TestClass]
[TestCategory( "Integration" )]
public class {{e}}RepositoryTests
{
{%- if cookiecutter.database == "PostgreSql" %}
    private static readonly PostgreSqlContainer Container = new PostgreSqlBuilder( "postgres:18" ).Build();
{%- else %}
    private static readonly MongoDbContainer Container = new MongoDbBuilder( "mongo:8" ).Build();
{%- endif %}

    private static IHost _host = null!;

    public TestContext TestContext { get; set; } = null!;

    [ClassInitialize]
    public static async Task InitializeAsync( TestContext context )
    {
        await Container.StartAsync( context.CancellationToken );
{% if cookiecutter.database == "PostgreSql" %}
        var connectionString = Container.GetConnectionString();
{%- else %}
        var connectionString = new UriBuilder( Container.GetConnectionString() )
        {
            Path = "{{db}}",
            Query = "authSource=admin"
        }.ToString();
{%- endif %}
        var exitCode = await RunMigrationsAsync( $"--ConnectionStrings:{{db}}={connectionString}" );
        Assert.AreEqual( 0, exitCode, "The migrations failed." );

        var builder = Host.CreateApplicationBuilder();
        builder.Configuration.AddInMemoryCollection( [new( "ConnectionStrings:{{db}}", connectionString )] );
        builder.AddServiceDefaults();
        builder.Add{{d}}Persistence( "{{db}}" );
{%- if cookiecutter.include_audit %}
        builder.Services.AddSingleton<ICurrentUser, TestUser>();
{%- endif %}
        _host = builder.Build();
    }

    [ClassCleanup]
    public static async Task CleanupAsync()
    {
        _host?.Dispose();
        await Container.DisposeAsync();
    }

    [TestMethod]
    public async Task Finds_what_was_added()
    {
        var added = Create( "First" );
        await Use( x => x.AddAsync( added, TestContext.CancellationToken ) );

        var found = await Use( x => x.FindAsync( added.Id, TestContext.CancellationToken ) );

        Assert.AreEqual( added, found );
    }

    [TestMethod]
    public async Task Updates_only_an_existing_{{e|lower}}()
    {
        var added = Create( "Before" );
        await Use( x => x.AddAsync( added, TestContext.CancellationToken ) );
        var changed = added with { Name = "After" };

        Assert.IsTrue( await Use( x => x.UpdateAsync( changed, TestContext.CancellationToken ) ) );
        Assert.IsFalse( await Use( x => x.UpdateAsync( Create( "Missing" ), TestContext.CancellationToken ) ) );
        Assert.AreEqual( changed, await Use( x => x.FindAsync( added.Id, TestContext.CancellationToken ) ) );
    }
{% if cookiecutter.include_audit %}
    [TestMethod]
    public async Task Records_who_changed_what()
    {
        var added = Create( "Before" );
        await Use( x => x.AddAsync( added, TestContext.CancellationToken ) );
        await Use( x => x.UpdateAsync( added with { Name = "After" }, TestContext.CancellationToken ) );

        await using var scope = _host.Services.CreateAsyncScope();
{%- if cookiecutter.database == "PostgreSql" %}
        var entries = await scope.ServiceProvider.GetRequiredService<{{d}}DbContext>().{{e}}Audits
            .Where( x => x.{{e}}Id == added.Id )
            .OrderBy( x => x.ChangedAt )
            .ToListAsync( TestContext.CancellationToken );
{%- else %}
        var entries = await scope.ServiceProvider.GetRequiredService<IMongoDatabase>()
            .GetCollection<{{e}}Audit>( "{{e|lower}}_audit" )
            .Find( x => x.{{e}}Id == added.Id )
            .SortBy( x => x.ChangedAt )
            .ToListAsync( TestContext.CancellationToken );
{%- endif %}

        CollectionAssert.AreEqual( new[] { "Created", "Updated" }, entries.Select( x => x.Action ).ToArray() );
        Assert.IsTrue( entries.All( x => x.ChangedBy == "test-user" ) );
        Assert.Contains( "After", entries[1].Data );
    }

    private class TestUser : ICurrentUser
    {
        public string Id => "test-user";
    }
{% endif %}
    [TestMethod]
    public async Task Reports_a_healthy_database()
    {
        var report = await _host.Services.GetRequiredService<HealthCheckService>()
            .CheckHealthAsync( TestContext.CancellationToken );

        Assert.IsNotEmpty( report.Entries );
        Assert.AreEqual( HealthStatus.Healthy, report.Status, string.Join( ", ", report.Entries.Values.Select( x => x.Exception ) ) );
    }

    private static {{e}} Create( string name ) => new()
    {
        Id = Guid.CreateVersion7(),
        Name = name,
        Description = "Description",
        // Databases keep less precision than .NET does.
        CreatedAt = new DateTimeOffset( 2026, 1, 2, 3, 4, 5, TimeSpan.Zero )
    };

    // A new scope for each call, so that nothing is read back from memory.
    private static async Task<T> Use<T>( Func<I{{e}}Repository, Task<T>> action )
    {
        await using var scope = _host.Services.CreateAsyncScope();
        return await action( scope.ServiceProvider.GetRequiredService<I{{e}}Repository>() );
    }

    private static Task Use( Func<I{{e}}Repository, Task> action ) =>
        Use( async repository =>
        {
            await action( repository );
            return true;
        } );

    private static async Task<int> RunMigrationsAsync( params string[] args )
    {
        var entryPoint = Assembly.Load( "{{ns}}.Migrations" ).EntryPoint!;
        return entryPoint.Invoke( null, [args] ) switch
        {
            Task<int> task => await task,
            int exitCode => exitCode,
            _ => 0
        };
    }
}
