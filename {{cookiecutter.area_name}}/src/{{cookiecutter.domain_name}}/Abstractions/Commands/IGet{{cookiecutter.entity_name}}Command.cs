{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
using Hyperbee.Pipeline.Commands;

namespace {{ns}}.{{d}}.Abstractions.Commands;

public record Get{{e}}Input( Guid Id );

public interface IGet{{e}}Command : ICommandFunction<Get{{e}}Input, {{e}}>;
