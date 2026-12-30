{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
using {{ns}}.{{d}}.Abstractions;

namespace {{ns}}.{{d}}.Api.Configuration;

internal class HttpCurrentUser( IHttpContextAccessor accessor ) : ICurrentUser
{
    public string? Id => accessor.HttpContext?.User.FindFirst( "sub" )?.Value;
}
