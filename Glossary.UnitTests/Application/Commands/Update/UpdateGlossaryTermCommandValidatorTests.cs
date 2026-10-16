using Glossary.Application.Commands.Update;

namespace Glossary.UnitTests.Application.Commands.Update;

public class UpdateGlossaryTermCommandValidatorTests
{
    private readonly UpdateGlossaryTermCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidData_ShouldNotHaveErrors()
    {
        var command = new UpdateGlossaryTermCommand(
            Guid.NewGuid(),
            "Clean Architecture",
            "An architectural approach that separates concerns.");

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithEmptyId_ShouldHaveError()
    {
        var command = new UpdateGlossaryTermCommand(
            Guid.Empty,
            "Clean Architecture",
            "A valid definition.");

        var result = _validator.Validate(command);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == nameof(command.Id));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_WithEmptyTerm_ShouldHaveError(string term)
    {
        var command = new UpdateGlossaryTermCommand(
            Guid.NewGuid(),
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
        var command = new UpdateGlossaryTermCommand(
            Guid.NewGuid(),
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
        var command = new UpdateGlossaryTermCommand(
            Guid.NewGuid(),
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
        var command = new UpdateGlossaryTermCommand(
            Guid.NewGuid(),
            "Clean Architecture",
            new string('a', 4001));

        var result = _validator.Validate(command);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == nameof(command.Definition));
    }
}
