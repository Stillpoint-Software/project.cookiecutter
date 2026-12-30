{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace {{ns}}.Hosting.Configuration;

internal static class KeyVaultExtensions
{
    private const string ConnectionName = "key-vault";

    /// <summary>
    /// Adds the vault's secrets to configuration when ConnectionStrings:key-vault holds a vault address.
    /// The secret "ConnectionStrings--{{db}}" becomes "ConnectionStrings:{{db}}". A secret wins over the
    /// same setting from any other source.
    /// </summary>
    public static void AddKeyVaultSecrets( this IHostApplicationBuilder builder )
    {
        if ( !string.IsNullOrWhiteSpace( builder.Configuration.GetConnectionString( ConnectionName ) ) )
            builder.Configuration.AddAzureKeyVaultSecrets( ConnectionName );
    }
}
