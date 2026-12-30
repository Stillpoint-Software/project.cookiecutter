{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
using System.Text.Json;
using {{ns}}.{{d}}.Abstractions;

namespace {{ns}}.{{d}}.Persistence;

/// <summary>One change to one {{e}}.</summary>
public record {{e}}Audit
{
    public required Guid Id { get; init; }
    public required Guid {{e}}Id { get; init; }
    public required string Action { get; init; }
    public required string? ChangedBy { get; init; }
    public required DateTimeOffset ChangedAt { get; init; }

    /// <summary>The {{e}} after the change, as JSON.</summary>
    public required string Data { get; init; }

    internal static {{e}}Audit Create( string action, {{e}} {{v}}, ICurrentUser currentUser, TimeProvider timeProvider ) => new()
    {
        Id = Guid.CreateVersion7(),
        {{e}}Id = {{v}}.Id,
        Action = action,
        ChangedBy = currentUser.Id,
        ChangedAt = timeProvider.GetUtcNow(),
        Data = JsonSerializer.Serialize( {{v}} )
    };
}
