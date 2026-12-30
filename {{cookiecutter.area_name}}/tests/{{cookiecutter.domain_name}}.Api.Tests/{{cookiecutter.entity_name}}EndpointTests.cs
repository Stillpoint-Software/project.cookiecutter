{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
using System.Net;
using System.Net.Http.Json;
using {{ns}}.{{d}}.Abstractions;
using {{ns}}.{{d}}.Api.Contracts;
using NSubstitute;

namespace {{ns}}.{{d}}.Api.Tests;

[TestClass]
public class {{e}}EndpointTests
{
    private readonly ApiFactory _factory = new();
    private HttpClient _client = null!;

    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
{%- if cookiecutter.include_oauth %}
    public void Initialize()
    {
        _client = _factory.CreateClient();
        _client.DefaultRequestHeaders.Authorization = new( "Bearer", TestTokens.Create() );
    }
{%- else %}
    public void Initialize() => _client = _factory.CreateClient();
{%- endif %}

    [TestCleanup]
    public void Cleanup() => _factory.Dispose();

    [TestMethod]
    public async Task Post_creates_and_returns_the_location()
    {
        var response = await _client.PostAsJsonAsync( "/{{d|lower}}", new Create{{e}}Request( "First", null ), TestContext.CancellationToken );

        Assert.AreEqual( HttpStatusCode.Created, response.StatusCode );
        var body = await response.Content.ReadFromJsonAsync<{{e}}Response>( TestContext.CancellationToken );
        Assert.AreEqual( $"/{{d|lower}}/{body!.Id}", response.Headers.Location?.ToString() );
    }

    [TestMethod]
    public async Task Post_rejects_an_empty_name()
    {
        var response = await _client.PostAsJsonAsync( "/{{d|lower}}", new Create{{e}}Request( "", null ), TestContext.CancellationToken );

        Assert.AreEqual( HttpStatusCode.UnprocessableEntity, response.StatusCode );
    }

    [TestMethod]
    public async Task Get_returns_an_existing_{{e|lower}}()
    {
        var existing = new {{e}} { Id = Guid.NewGuid(), Name = "First", CreatedAt = DateTimeOffset.UnixEpoch };
        _factory.Repository.FindAsync( existing.Id, Arg.Any<CancellationToken>() ).Returns( existing );

        var body = await _client.GetFromJsonAsync<{{e}}Response>( $"/{{d|lower}}/{existing.Id}", TestContext.CancellationToken );

        Assert.AreEqual( "First", body!.Name );
    }

    [TestMethod]
    public async Task Get_returns_404_for_an_unknown_id()
    {
        var response = await _client.GetAsync( $"/{{d|lower}}/{Guid.NewGuid()}", TestContext.CancellationToken );

        Assert.AreEqual( HttpStatusCode.NotFound, response.StatusCode );
    }

    [TestMethod]
    [DataRow( "/alive", HttpStatusCode.OK )]
    [DataRow( "/health", HttpStatusCode.OK )]
    [DataRow( "/ready", HttpStatusCode.OK )]
    [DataRow( "/startup", HttpStatusCode.ServiceUnavailable )] // these tests have no database
    public async Task Health_endpoints_answer_outside_development( string path, HttpStatusCode expected )
    {
        var response = await _client.GetAsync( path, TestContext.CancellationToken );

        Assert.AreEqual( expected, response.StatusCode );
    }
}
