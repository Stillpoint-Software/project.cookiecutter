{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
using {{ns}}.{{d}}.Abstractions.Commands;
using FluentValidation;

namespace {{ns}}.{{d}}.Validators;

public class Update{{e}}InputValidator : AbstractValidator<Update{{e}}Input>
{
    public Update{{e}}InputValidator()
    {
        RuleFor( x => x.Name ).NotEmpty().MaximumLength( 200 );
        RuleFor( x => x.Description ).MaximumLength( 2000 );
    }
}
