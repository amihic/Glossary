using Glossary.Application.Commands.Register;

namespace Glossary.UnitTests.Application.Commands.Register;

public class RegisterAuthorCommandValidatorTests
{
    private readonly RegisterAuthorCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidData_ShouldNotHaveErrors()
    {
        var command = new RegisterAuthorCommand(
            "author@example.com",
            "Password123!");

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithEmptyEmail_ShouldHaveError()
    {
        var command = new RegisterAuthorCommand(
            "",
            "Password123!");

        var result = _validator.Validate(command);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == nameof(command.Email));
    }

    [Fact]
    public void Validate_WithInvalidEmail_ShouldHaveError()
    {
        var command = new RegisterAuthorCommand(
            "not-an-email",
            "Password123!");

        var result = _validator.Validate(command);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == nameof(command.Email));
    }

    [Fact]
    public void Validate_WithEmptyPassword_ShouldHaveError()
    {
        var command = new RegisterAuthorCommand(
            "author@example.com",
            "");

        var result = _validator.Validate(command);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == nameof(command.Password));
    }

    [Fact]
    public void Validate_WithPasswordShorterThan8Characters_ShouldHaveError()
    {
        var command = new RegisterAuthorCommand(
            "author@example.com",
            "Short1!");

        var result = _validator.Validate(command);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == nameof(command.Password));
    }
}
