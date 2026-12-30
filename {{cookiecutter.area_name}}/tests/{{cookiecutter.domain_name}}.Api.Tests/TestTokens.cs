{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
using System.Security.Cryptography;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace {{ns}}.{{d}}.Api.Tests;

/// <summary>Issues access tokens with a key that exists only during the test run.</summary>
internal static class TestTokens
{
    public const string Audience = "test-audience";
    private const string Issuer = "test-issuer";
    private const string Section = "Authentication:Schemes:Bearer";

    private static readonly byte[] Key = RandomNumberGenerator.GetBytes( 32 );

    public static readonly Dictionary<string, string> Settings = new()
    {
        [$"{Section}:ValidIssuer"] = Issuer,
        [$"{Section}:ValidAudiences:0"] = Audience,
        [$"{Section}:SigningKeys:0:Issuer"] = Issuer,
        [$"{Section}:SigningKeys:0:Value"] = Convert.ToBase64String( Key )
    };

    public static string Create( string audience = Audience ) =>
        new JsonWebTokenHandler().CreateToken( new SecurityTokenDescriptor
        {
            Issuer = Issuer,
            Audience = audience,
            Claims = new Dictionary<string, object> { ["sub"] = "test-user" },
            SigningCredentials = new SigningCredentials( new SymmetricSecurityKey( Key ), SecurityAlgorithms.HmacSha256 )
        } );
}
