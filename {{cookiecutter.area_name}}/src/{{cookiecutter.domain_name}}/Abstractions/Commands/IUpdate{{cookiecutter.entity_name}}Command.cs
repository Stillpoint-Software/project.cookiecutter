{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
using Hyperbee.Pipeline.Commands;

namespace {{ns}}.{{d}}.Abstractions.Commands;

public record Update{{e}}Input( Guid Id, string Name, string? Description );

public interface IUpdate{{e}}Command : ICommandFunction<Update{{e}}Input, {{e}}>;
