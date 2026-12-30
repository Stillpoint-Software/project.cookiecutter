{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
using System.Net;
using System.Net.Http.Headers;

namespace {{ns}}.{{d}}.Api.Tests;

[TestClass]
public class AuthenticationTests
{
    private readonly ApiFactory _factory = new();

    public TestContext TestContext { get; set; } = null!;

    [TestCleanup]
    public void Cleanup() => _factory.Dispose();

    [TestMethod]
    public async Task Rejects_a_request_without_a_token() =>
        Assert.AreEqual( HttpStatusCode.Unauthorized, await GetAsync( null ) );

    [TestMethod]
    public async Task Rejects_a_token_for_another_audience() =>
        Assert.AreEqual( HttpStatusCode.Unauthorized, await GetAsync( TestTokens.Create( "another-audience" ) ) );

    [TestMethod]
    public async Task Accepts_a_valid_token() =>
        Assert.AreEqual( HttpStatusCode.NotFound, await GetAsync( TestTokens.Create() ) );

    private async Task<HttpStatusCode> GetAsync( string? token )
    {
        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = token is null ? null : new AuthenticationHeaderValue( "Bearer", token );

        var response = await client.GetAsync( $"/{{d|lower}}/{Guid.NewGuid()}", TestContext.CancellationToken );
        return response.StatusCode;
    }
}
