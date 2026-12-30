{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
// Runs the whole solution on your machine: dotnet run --project LocalHost

var builder = DistributedApplication.CreateBuilder( args );
{% if cookiecutter.database == "PostgreSql" %}
var database = builder.AddPostgres( "postgres" )
    .WithDataVolume( "{{cookiecutter.area_name|lower}}-postgres" )
    .AddDatabase( "{{db}}" );
{%- else %}
var database = builder.AddMongoDB( "mongo" )
    .WithDataVolume( "{{cookiecutter.area_name|lower}}-mongo" )
    .AddDatabase( "{{db}}" );
{%- endif %}
{%- if cookiecutter.include_azure_storage %}

var blobs = builder.AddAzureStorage( "storage" )
    .RunAsEmulator()
    .AddBlobs( "blobs" );
{%- endif %}

var migrations = builder.AddDotnetProject( "migrations", "../src/Migrations/Migrations.csproj" )
    .WithReference( database )
    .WaitFor( database );

builder.AddDotnetProject( "{{d|lower}}-api", "../src/{{d}}.Api/{{d}}.Api.csproj" )
    .WithReference( database )
    .WaitForCompletion( migrations )
{%- if cookiecutter.include_azure_storage %}
    .WithReference( blobs )
    .WaitFor( blobs )
{%- endif %}
    .WithHttpHealthCheck( "/startup" );

builder.Build().Run();
