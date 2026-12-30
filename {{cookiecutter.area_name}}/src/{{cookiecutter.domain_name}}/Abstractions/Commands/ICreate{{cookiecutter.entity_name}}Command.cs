{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
using Hyperbee.Pipeline.Commands;

namespace {{ns}}.{{d}}.Abstractions.Commands;

public record Create{{e}}Input( string Name, string? Description );

public interface ICreate{{e}}Command : ICommandFunction<Create{{e}}Input, {{e}}>;
