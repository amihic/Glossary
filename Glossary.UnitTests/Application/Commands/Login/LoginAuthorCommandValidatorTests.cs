using Glossary.Application.Commands.Login;

namespace Glossary.UnitTests.Application.Commands.Login;

public class LoginAuthorCommandValidatorTests
{
    private readonly LoginAuthorCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidData_ShouldNotHaveErrors()
    {
        var command = new LoginAuthorCommand(
            "author@example.com",
            "Password123!");

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithEmptyEmail_ShouldHaveError()
    {
        var command = new LoginAuthorCommand(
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
        var command = new LoginAuthorCommand(
            "invalid-email",
            "Password123!");

        var result = _validator.Validate(command);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == nameof(command.Email));
    }

    [Fact]
    public void Validate_WithEmptyPassword_ShouldHaveError()
    {
        var command = new LoginAuthorCommand(
            "author@example.com",
            "");

        var result = _validator.Validate(command);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == nameof(command.Password));
    }
}
