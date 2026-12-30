{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
using {{ns}}.Hosting;
using {{ns}}.Hosting.Logging;
using {{ns}}.{{d}}.Api.Configuration;
using Serilog;

LoggingExtensions.UseBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder( args );
    builder.AddServiceDefaults();
    Startup.ConfigureServices( builder );

    var app = builder.Build();
    Startup.Configure( app );

    await app.RunAsync();
    return 0;
}
catch ( Exception ex ) when ( ex is not HostAbortedException ) // build tools stop the host this way
{
    Log.Fatal( ex, "The host stopped unexpectedly" );
    return 1;
}
finally
{
    await Log.CloseAndFlushAsync();
}

// Lets the tests start this app.
public partial class Program;
