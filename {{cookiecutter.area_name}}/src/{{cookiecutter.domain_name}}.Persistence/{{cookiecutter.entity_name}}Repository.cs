{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
using {{ns}}.{{d}}.Abstractions;
{%- if cookiecutter.database == "PostgreSql" %}
using Microsoft.EntityFrameworkCore;
{%- else %}
using MongoDB.Driver;
{%- endif %}

namespace {{ns}}.{{d}}.Persistence;
{% if cookiecutter.database == "PostgreSql" %}
internal class {{e}}Repository( {{d}}DbContext db ) : I{{e}}Repository
{
    public Task<{{e}}?> FindAsync( Guid id, CancellationToken cancellationToken = default ) =>
        db.{{d}}.AsNoTracking().FirstOrDefaultAsync( x => x.Id == id, cancellationToken );

    public async Task AddAsync( {{e}} {{v}}, CancellationToken cancellationToken = default )
    {
        db.{{d}}.Add( {{v}} );
        await db.SaveChangesAsync( cancellationToken );
    }

    public async Task<bool> UpdateAsync( {{e}} {{v}}, CancellationToken cancellationToken = default ) =>
        await db.{{d}}
            .Where( x => x.Id == {{v}}.Id )
            .ExecuteUpdateAsync(
                set => set
                    .SetProperty( x => x.Name, {{v}}.Name )
                    .SetProperty( x => x.Description, {{v}}.Description ),
                cancellationToken ) == 1;
}
{%- else %}
internal class {{e}}Repository( IMongoDatabase database ) : I{{e}}Repository
{
    private readonly IMongoCollection<{{e}}> _collection = database.GetCollection<{{e}}>( "{{e|lower}}" );

    public async Task<{{e}}?> FindAsync( Guid id, CancellationToken cancellationToken = default ) =>
        await _collection.Find( x => x.Id == id ).FirstOrDefaultAsync( cancellationToken );

    public Task AddAsync( {{e}} {{v}}, CancellationToken cancellationToken = default ) =>
        _collection.InsertOneAsync( {{v}}, options: null, cancellationToken );

    public async Task<bool> UpdateAsync( {{e}} {{v}}, CancellationToken cancellationToken = default )
    {
        var result = await _collection.UpdateOneAsync(
            x => x.Id == {{v}}.Id,
            Builders<{{e}}>.Update
                .Set( x => x.Name, {{v}}.Name )
                .Set( x => x.Description, {{v}}.Description ),
            options: null,
            cancellationToken );

        return result.MatchedCount == 1;
    }
}
{%- endif %}
