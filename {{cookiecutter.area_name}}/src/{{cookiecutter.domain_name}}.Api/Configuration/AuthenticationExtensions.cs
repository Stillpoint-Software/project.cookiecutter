{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

namespace {{ns}}.{{d}}.Api.Configuration;

internal static class AuthenticationExtensions
{
    /// <summary>
    /// Requires a valid access token on every endpoint that does not allow anonymous access.
    /// The settings are in Authentication:Schemes:Bearer.
    /// </summary>
    public static IServiceCollection AddTokenAuthentication( this IServiceCollection services )
    {
        services.AddAuthentication( JwtBearerDefaults.AuthenticationScheme ).AddJwtBearer( options =>
        {
            options.MapInboundClaims = false;

            // Without these, a missing issuer or audience setting would turn that check off.
            options.TokenValidationParameters.ValidateIssuer = true;
            options.TokenValidationParameters.ValidateAudience = true;
        } );

        services.AddAuthorizationBuilder()
            .SetFallbackPolicy( new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build() );

        return services;
    }
}
