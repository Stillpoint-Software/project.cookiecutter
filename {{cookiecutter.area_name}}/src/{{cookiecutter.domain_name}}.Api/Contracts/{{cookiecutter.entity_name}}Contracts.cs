{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
using {{ns}}.{{d}}.Abstractions;
using {{ns}}.{{d}}.Abstractions.Commands;

namespace {{ns}}.{{d}}.Api.Contracts;

public record Create{{e}}Request( string Name, string? Description )
{
    internal Create{{e}}Input ToInput() => new( Name, Description );
}

public record Update{{e}}Request( string Name, string? Description )
{
    internal Update{{e}}Input ToInput( Guid id ) => new( id, Name, Description );
}

public record {{e}}Response( Guid Id, string Name, string? Description, DateTimeOffset CreatedAt )
{
    internal static {{e}}Response From( {{e}} {{v}} ) =>
        new( {{v}}.Id, {{v}}.Name, {{v}}.Description, {{v}}.CreatedAt );
}
