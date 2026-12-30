{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
using {{ns}}.{{d}}.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace {{ns}}.{{d}}.Persistence;

/// <summary>Maps {{d}} to tables that the Migrations project creates.</summary>
public class {{d}}DbContext( DbContextOptions<{{d}}DbContext> options ) : DbContext( options )
{
    public DbSet<{{e}}> {{d}} => Set<{{e}}>();
{%- if cookiecutter.include_audit %}

    public DbSet<{{e}}Audit> {{e}}Audits => Set<{{e}}Audit>();
{%- endif %}

    protected override void OnModelCreating( ModelBuilder modelBuilder )
    {
        modelBuilder.HasDefaultSchema( "{{d|lower}}" );

        modelBuilder.Entity<{{e}}>( {{v}} =>
        {
            {{v}}.ToTable( "{{e|lower}}" );
            {{v}}.HasKey( x => x.Id );
            {{v}}.Property( x => x.Id ).HasColumnName( "id" ).ValueGeneratedNever();
            {{v}}.Property( x => x.Name ).HasColumnName( "name" );
            {{v}}.Property( x => x.Description ).HasColumnName( "description" );
            {{v}}.Property( x => x.CreatedAt ).HasColumnName( "created_at" );
        } );
{%- if cookiecutter.include_audit %}

        modelBuilder.Entity<{{e}}Audit>( audit =>
        {
            audit.ToTable( "{{e|lower}}_audit" );
            audit.HasKey( x => x.Id );
            audit.Property( x => x.Id ).HasColumnName( "id" ).ValueGeneratedNever();
            audit.Property( x => x.{{e}}Id ).HasColumnName( "{{e|lower}}_id" );
            audit.Property( x => x.Action ).HasColumnName( "action" );
            audit.Property( x => x.ChangedBy ).HasColumnName( "changed_by" );
            audit.Property( x => x.ChangedAt ).HasColumnName( "changed_at" );
            audit.Property( x => x.Data ).HasColumnName( "data" ).HasColumnType( "jsonb" );
        } );
{%- endif %}
    }
}
