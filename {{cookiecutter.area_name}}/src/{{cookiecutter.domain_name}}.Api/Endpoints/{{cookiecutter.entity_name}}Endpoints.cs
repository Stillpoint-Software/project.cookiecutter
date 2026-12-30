{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
using {{ns}}.{{d}}.Abstractions.Commands;
using {{ns}}.{{d}}.Api.Contracts;
using Hyperbee.Pipeline.AspNetCore.Extensions;

namespace {{ns}}.{{d}}.Api.Endpoints;

internal static class {{e}}Endpoints
{
    private const string BasePath = "/{{d|lower}}";

    public static RouteGroupBuilder Map{{e}}Endpoints( this IEndpointRouteBuilder endpoints )
    {
        var group = endpoints.MapGroup( BasePath ).WithTags( "{{d}}" );

        group.MapPost( "/", CreateAsync )
            .Produces<{{e}}Response>( StatusCodes.Status201Created )
            .ProducesProblem( StatusCodes.Status422UnprocessableEntity );

        group.MapGet( "/{id:guid}", GetAsync )
            .Produces<{{e}}Response>()
            .ProducesProblem( StatusCodes.Status404NotFound );

        group.MapPut( "/{id:guid}", UpdateAsync )
            .Produces<{{e}}Response>()
            .ProducesProblem( StatusCodes.Status404NotFound )
            .ProducesProblem( StatusCodes.Status422UnprocessableEntity );

        return group;
    }

    /// <summary>Creates one {{e|lower}}.</summary>
    private static async Task<IResult> CreateAsync( Create{{e}}Request request, ICreate{{e}}Command command, CancellationToken cancellationToken )
    {
        var result = await command.ExecuteAsync( request.ToInput(), cancellationToken );
        return result.ToResult( x => Results.Created( $"{BasePath}/{x.Id}", {{e}}Response.From( x ) ) );
    }

    /// <summary>Gets one {{e|lower}}.</summary>
    private static async Task<IResult> GetAsync( Guid id, IGet{{e}}Command command, CancellationToken cancellationToken )
    {
        var result = await command.ExecuteAsync( new Get{{e}}Input( id ), cancellationToken );
        return result.ToResult( {{e}}Response.From );
    }

    /// <summary>Changes the name and description of one {{e|lower}}.</summary>
    private static async Task<IResult> UpdateAsync( Guid id, Update{{e}}Request request, IUpdate{{e}}Command command, CancellationToken cancellationToken )
    {
        var result = await command.ExecuteAsync( request.ToInput( id ), cancellationToken );
        return result.ToResult( {{e}}Response.From );
    }
}
