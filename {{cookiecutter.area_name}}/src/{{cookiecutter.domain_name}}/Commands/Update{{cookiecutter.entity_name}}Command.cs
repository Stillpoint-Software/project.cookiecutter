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

internal class Update{{e}}Command(
    I{{e}}Repository repository,
    IPipelineContextFactory contextFactory,
    ILogger<Update{{e}}Command> logger )
    : CommandFunction<Update{{e}}Input, {{e}}>( contextFactory, logger ), IUpdate{{e}}Command
{
    protected override FunctionAsync<Update{{e}}Input, {{e}}> CreatePipeline() =>
        PipelineFactory
            .Start<Update{{e}}Input>()
            .ValidateAsync()
            .PipeAsync( UpdateAsync )
            .Build();

    private async Task<{{e}}> UpdateAsync( IPipelineContext context, Update{{e}}Input input )
    {
        var existing = await repository.FindAsync( input.Id, context.CancellationToken );
        var updated = existing is null ? null : existing with { Name = input.Name, Description = input.Description };

        if ( updated is null || !await repository.UpdateAsync( updated, context.CancellationToken ) )
            context.FailAfter( new NotFoundValidationFailure( nameof( input.Id ), "{{e}} not found." ) );

        return updated!;
    }
}
