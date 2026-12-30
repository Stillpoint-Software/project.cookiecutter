{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
using {{ns}}.{{d}}.Abstractions;
using Hyperbee.Pipeline.Context;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace {{ns}}.{{d}}.Api.Tests;

/// <summary>Starts the real app with a substitute for the database.</summary>
internal sealed class ApiFactory : WebApplicationFactory<Program>
{
    public I{{e}}Repository Repository { get; } = Substitute.For<I{{e}}Repository>();

    protected override void ConfigureWebHost( IWebHostBuilder builder )
    {
        builder.UseEnvironment( "Testing" );

        // Nothing listens here. A test that reaches for the database fails.
        builder.UseSetting( "ConnectionStrings:{{db}}", "{% if cookiecutter.database == "PostgreSql" %}Host=localhost;Port=1;Database={{db}}{% else %}mongodb://localhost:1/{{db}}{% endif %}" );
{%- if cookiecutter.include_oauth %}

        foreach ( var (key, value) in TestTokens.Settings )
            builder.UseSetting( key, value );
{%- endif %}

        builder.ConfigureTestServices( services =>
        {
            services.AddSingleton( Repository );

            // The pipeline keeps one factory per process. Without a reset, the second app that a test run
            // starts would use the services of the first one, which are disposed by then.
            services.AddSingleton( provider => PipelineContextFactory.CreateFactory( provider, resetFactory: true ) );
        } );
    }
}
