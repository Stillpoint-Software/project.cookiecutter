{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
namespace {{ns}}.{{d}}.Abstractions;

/// <summary>Who is making the change, for the audit trail.</summary>
public interface ICurrentUser
{
    /// <summary>The user's id, or <c>null</c> when nobody is signed in.</summary>
    string? Id { get; }
}
