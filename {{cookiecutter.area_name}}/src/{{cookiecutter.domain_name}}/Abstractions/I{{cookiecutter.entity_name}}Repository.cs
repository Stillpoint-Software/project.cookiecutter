{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
namespace {{ns}}.{{d}}.Abstractions;

/// <summary>Storage for {{d}}. Implemented in {{d}}.Persistence.</summary>
public interface I{{e}}Repository
{
    Task<{{e}}?> FindAsync( Guid id, CancellationToken cancellationToken = default );

    Task AddAsync( {{e}} {{v}}, CancellationToken cancellationToken = default );

    /// <returns><c>false</c> when there is no {{e}} with this id.</returns>
    Task<bool> UpdateAsync( {{e}} {{v}}, CancellationToken cancellationToken = default );
}
