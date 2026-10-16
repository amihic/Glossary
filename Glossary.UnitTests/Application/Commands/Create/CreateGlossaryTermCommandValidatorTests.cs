using Glossary.Application.Commands.Create;

namespace Glossary.UnitTests.Application.Commands.Create;

public class CreateGlossaryTermCommandValidatorTests
{
    private readonly CreateGlossaryTermCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidData_ShouldNotHaveErrors()
    {
        var command = new CreateGlossaryTermCommand(
            "Clean Architecture",
            "An architectural approach that separates concerns.");

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_WithEmptyTerm_ShouldHaveError(string term)
    {
        var command = new CreateGlossaryTermCommand(
            term,
            "A valid definition.");

        var result = _validator.Validate(command);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == nameof(command.Term));
    }

    [Fact]
    public void Validate_WhenTermExceeds200Characters_ShouldHaveError()
    {
        var command = new CreateGlossaryTermCommand(
            new string('a', 201),
            "A valid definition.");

        var result = _validator.Validate(command);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == nameof(command.Term));
    }

    [Fact]
    public void Validate_WithEmptyDefinition_ShouldHaveError()
    {
        var command = new CreateGlossaryTermCommand(
            "Clean Architecture",
            "");

        var result = _validator.Validate(command);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == nameof(command.Definition));
    }

    [Fact]
    public void Validate_WhenDefinitionExceeds4000Characters_ShouldHaveError()
    {
        var command = new CreateGlossaryTermCommand(
            "Clean Architecture",
            new string('a', 4001));

        var result = _validator.Validate(command);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == nameof(command.Definition));
    }
}
