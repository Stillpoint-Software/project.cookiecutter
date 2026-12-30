{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
using {{ns}}.{{d}}.Abstractions;
using {{ns}}.{{d}}.Abstractions.Commands;
using {{ns}}.{{d}}.Commands;
using {{ns}}.{{d}}.Validators;
using Hyperbee.Pipeline.TestHelpers;
using Hyperbee.Pipeline.Validation;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace {{ns}}.{{d}}.Tests;

[TestClass]
public class Update{{e}}CommandTests
{
    private readonly I{{e}}Repository _repository = Substitute.For<I{{e}}Repository>();

    [TestMethod]
    public async Task Keeps_the_id_and_creation_time()
    {
        var existing = new {{e}} { Id = Guid.NewGuid(), Name = "Old", CreatedAt = DateTimeOffset.UnixEpoch };
        _repository.FindAsync( existing.Id, Arg.Any<CancellationToken>() ).Returns( existing );
        _repository.UpdateAsync( Arg.Any<{{e}}>(), Arg.Any<CancellationToken>() ).Returns( true );

        var result = await CreateCommand().ExecuteAsync( new Update{{e}}Input( existing.Id, "New", "Changed" ) );

        Assert.AreEqual( existing with { Name = "New", Description = "Changed" }, result.Result );
    }

    [TestMethod]
    public async Task Reports_a_missing_{{e|lower}}()
    {
        var result = await CreateCommand().ExecuteAsync( new Update{{e}}Input( Guid.NewGuid(), "New", null ) );

        Assert.IsInstanceOfType<NotFoundValidationFailure>( result.Context.ValidationFailures().Single() );
    }

    private Update{{e}}Command CreateCommand()
    {
        var contextFactory = new PipelineContextFactoryFixture()
            .WithValidator<Update{{e}}Input, Update{{e}}InputValidator>()
            .Create();

        return new Update{{e}}Command( _repository, contextFactory, NullLogger<Update{{e}}Command>.Instance );
    }
}
