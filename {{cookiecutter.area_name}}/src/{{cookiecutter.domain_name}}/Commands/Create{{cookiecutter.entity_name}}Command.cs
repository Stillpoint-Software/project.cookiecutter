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

internal class Create{{e}}Command(
    I{{e}}Repository repository,
    TimeProvider timeProvider,
    IPipelineContextFactory contextFactory,
    ILogger<Create{{e}}Command> logger )
    : CommandFunction<Create{{e}}Input, {{e}}>( contextFactory, logger ), ICreate{{e}}Command
{
    protected override FunctionAsync<Create{{e}}Input, {{e}}> CreatePipeline() =>
        PipelineFactory
            .Start<Create{{e}}Input>()
            .ValidateAsync()
            .Pipe( Create )
            .PipeAsync( SaveAsync )
            .Build();

    private {{e}} Create( IPipelineContext context, Create{{e}}Input input ) => new()
    {
        Id = Guid.CreateVersion7(),
        Name = input.Name,
        Description = input.Description,
        CreatedAt = timeProvider.GetUtcNow()
    };

    private async Task<{{e}}> SaveAsync( IPipelineContext context, {{e}} {{v}} )
    {
        await repository.AddAsync( {{v}}, context.CancellationToken );
        return {{v}};
    }
}
