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
public class Create{{e}}CommandTests
{
    private readonly I{{e}}Repository _repository = Substitute.For<I{{e}}Repository>();

    [TestMethod]
    public async Task Saves_a_valid_{{e|lower}}()
    {
        var result = await CreateCommand().ExecuteAsync( new Create{{e}}Input( "First", "Description" ) );

        Assert.AreEqual( "First", result.Result.Name );
        Assert.AreNotEqual( Guid.Empty, result.Result.Id );
        await _repository.Received( 1 ).AddAsync( result.Result, Arg.Any<CancellationToken>() );
    }

    [TestMethod]
    public async Task Rejects_an_empty_name()
    {
        var result = await CreateCommand().ExecuteAsync( new Create{{e}}Input( "", null ) );

        Assert.IsFalse( result.Context.IsValid() );
        await _repository.DidNotReceiveWithAnyArgs().AddAsync( default!, CancellationToken.None );
    }

    private Create{{e}}Command CreateCommand()
    {
        var contextFactory = new PipelineContextFactoryFixture()
            .WithValidator<Create{{e}}Input, Create{{e}}InputValidator>()
            .Create();

        return new Create{{e}}Command( _repository, TimeProvider.System, contextFactory, NullLogger<Create{{e}}Command>.Instance );
    }
}
