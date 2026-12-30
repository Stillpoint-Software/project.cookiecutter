{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
using {{ns}}.{{d}}.Abstractions;
using {{ns}}.{{d}}.Abstractions.Commands;
using Hyperbee.Pipeline;
using Hyperbee.Pipeline.Commands;
using Hyperbee.Pipeline.Context;
using Hyperbee.Pipeline.Validation;
using Microsoft.Extensions.Logging;

namespace {{ns}}.{{d}}.Commands;

internal class Get{{e}}Command(
    I{{e}}Repository repository,
    IPipelineContextFactory contextFactory,
    ILogger<Get{{e}}Command> logger )
    : CommandFunction<Get{{e}}Input, {{e}}>( contextFactory, logger ), IGet{{e}}Command
{
    protected override FunctionAsync<Get{{e}}Input, {{e}}> CreatePipeline() =>
        PipelineFactory
            .Start<Get{{e}}Input>()
            .PipeAsync( FindAsync )
            .Build();

    private async Task<{{e}}> FindAsync( IPipelineContext context, Get{{e}}Input input )
    {
        var {{v}} = await repository.FindAsync( input.Id, context.CancellationToken );

        if ( {{v}} is null )
            context.FailAfter( new NotFoundValidationFailure( nameof( input.Id ), "{{e}} not found." ) );

        return {{v}}!;
    }
}
