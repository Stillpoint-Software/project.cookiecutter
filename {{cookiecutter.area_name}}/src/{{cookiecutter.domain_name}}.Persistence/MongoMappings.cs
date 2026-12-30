{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
using {{ns}}.{{d}}.Abstractions;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace {{ns}}.{{d}}.Persistence;

internal static class MongoMappings
{
    private static readonly Lazy<bool> Registered = new( () =>
    {
        BsonClassMap.RegisterClassMap<{{e}}>( map =>
        {
            map.AutoMap();
            map.MapIdMember( x => x.Id ).SetSerializer( new GuidSerializer( GuidRepresentation.Standard ) );
            map.MapMember( x => x.CreatedAt ).SetSerializer( new DateTimeOffsetSerializer( BsonType.DateTime ) );
        } );
{%- if cookiecutter.include_audit %}

        BsonClassMap.RegisterClassMap<{{e}}Audit>( map =>
        {
            map.AutoMap();
            map.MapIdMember( x => x.Id ).SetSerializer( new GuidSerializer( GuidRepresentation.Standard ) );
            map.MapMember( x => x.{{e}}Id ).SetSerializer( new GuidSerializer( GuidRepresentation.Standard ) );
            map.MapMember( x => x.ChangedAt ).SetSerializer( new DateTimeOffsetSerializer( BsonType.DateTime ) );
        } );
{%- endif %}
        return true;
    } );

    // The driver keeps one global map per type, and throws when a type is registered twice.
    public static void Register() => _ = Registered.Value;
}
