{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
using {{ns}}.Hosting;
using {{ns}}.Hosting.Logging;
using Hyperbee.Migrations;
{%- if cookiecutter.database == "PostgreSql" %}
using Hyperbee.Migrations.Providers.Postgres;
using Npgsql;
{%- else %}
using Hyperbee.Migrations.Providers.MongoDB;
using MongoDB.Driver;
{%- endif %}
using Serilog;

// Runs the pending migrations and exits. The exit code is 0 only when all of them succeed.

LoggingExtensions.UseBootstrapLogger();

try
{
    var builder = Host.CreateApplicationBuilder( args );
    builder.AddServiceDefaults();

    var connectionString = builder.Configuration.GetConnectionString( "{{db}}" )
        ?? throw new InvalidOperationException( "ConnectionStrings:{{db}} is not set." );
{% if cookiecutter.database == "PostgreSql" %}
    builder.Services.AddSingleton( NpgsqlDataSource.Create( connectionString ) );
    builder.Services.AddPostgresMigrations();
{%- else %}
    builder.Services.AddSingleton<IMongoClient>( new MongoClient( connectionString ) );
    builder.Services.AddMongoDBMigrations();
{%- endif %}

    using var host = builder.Build();
    using var stop = new CancellationTokenSource();
    Console.CancelKeyPress += ( _, e ) =>
    {
        e.Cancel = true;
        stop.Cancel();
    };

    await host.StartAsync( stop.Token );
    await host.Services.GetRequiredService<MigrationRunner>().RunAsync( stop.Token );
    await host.StopAsync( CancellationToken.None );
    return 0;
}
catch ( Exception ex )
{
    Log.Fatal( ex, "The migrations failed" );
    return 1;
}
finally
{
    await Log.CloseAndFlushAsync();
}
