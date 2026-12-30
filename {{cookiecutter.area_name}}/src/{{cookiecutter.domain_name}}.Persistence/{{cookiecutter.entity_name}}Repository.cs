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
internal class {{e}}Repository( {{d}}DbContext db{% if cookiecutter.include_audit %}, ICurrentUser currentUser, TimeProvider timeProvider{% endif %} ) : I{{e}}Repository
{
    public Task<{{e}}?> FindAsync( Guid id, CancellationToken cancellationToken = default ) =>
        db.{{d}}.AsNoTracking().FirstOrDefaultAsync( x => x.Id == id, cancellationToken );

    public async Task AddAsync( {{e}} {{v}}, CancellationToken cancellationToken = default )
    {
        db.{{d}}.Add( {{v}} );
{%- if cookiecutter.include_audit %}
        db.{{e}}Audits.Add( {{e}}Audit.Create( "Created", {{v}}, currentUser, timeProvider ) );
{%- endif %}
        await SaveAsync( cancellationToken );
    }

    public async Task<bool> UpdateAsync( {{e}} {{v}}, CancellationToken cancellationToken = default )
    {
        db.{{d}}.Update( {{v}} );
{%- if cookiecutter.include_audit %}
        db.{{e}}Audits.Add( {{e}}Audit.Create( "Updated", {{v}}, currentUser, timeProvider ) );
{%- endif %}

        try
        {
            await SaveAsync( cancellationToken );
            return true;
        }
        catch ( DbUpdateConcurrencyException ) // no row has this id
        {
            return false;
        }
    }

    private async Task SaveAsync( CancellationToken cancellationToken )
    {
        try
        {
            await db.SaveChangesAsync( cancellationToken );
        }
        finally
        {
            // Each call stands alone, also when two of them share a scope.
            db.ChangeTracker.Clear();
        }
    }
}
{%- else %}
internal class {{e}}Repository( IMongoDatabase database{% if cookiecutter.include_audit %}, ICurrentUser currentUser, TimeProvider timeProvider{% endif %} ) : I{{e}}Repository
{
    private readonly IMongoCollection<{{e}}> _collection = database.GetCollection<{{e}}>( "{{e|lower}}" );
{%- if cookiecutter.include_audit %}
    private readonly IMongoCollection<{{e}}Audit> _audit = database.GetCollection<{{e}}Audit>( "{{e|lower}}_audit" );
{%- endif %}

    public async Task<{{e}}?> FindAsync( Guid id, CancellationToken cancellationToken = default ) =>
        await _collection.Find( x => x.Id == id ).FirstOrDefaultAsync( cancellationToken );

    public {% if cookiecutter.include_audit %}async {% endif %}Task AddAsync( {{e}} {{v}}, CancellationToken cancellationToken = default )
{%- if cookiecutter.include_audit %}
    {
        await _collection.InsertOneAsync( {{v}}, options: null, cancellationToken );
        await AuditAsync( "Created", {{v}} );
    }
{%- else %} =>
        _collection.InsertOneAsync( {{v}}, options: null, cancellationToken );
{%- endif %}

    public async Task<bool> UpdateAsync( {{e}} {{v}}, CancellationToken cancellationToken = default )
    {
        var result = await _collection.UpdateOneAsync(
            x => x.Id == {{v}}.Id,
            Builders<{{e}}>.Update
                .Set( x => x.Name, {{v}}.Name )
                .Set( x => x.Description, {{v}}.Description ),
            options: null,
            cancellationToken );
{% if cookiecutter.include_audit %}
        if ( result.MatchedCount == 0 )
            return false;

        await AuditAsync( "Updated", {{v}} );
        return true;
{%- else %}
        return result.MatchedCount == 1;
{%- endif %}
    }
{%- if cookiecutter.include_audit %}

    // The change is already saved, so a canceled request must not stop this write. To save both or neither,
    // use a transaction. MongoDB supports those only on a replica set.
    private Task AuditAsync( string action, {{e}} {{v}} ) =>
        _audit.InsertOneAsync( {{e}}Audit.Create( action, {{v}}, currentUser, timeProvider ), options: null, CancellationToken.None );
{%- endif %}
}
{%- endif %}
