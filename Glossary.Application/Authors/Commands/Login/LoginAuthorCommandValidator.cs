
using FluentValidation;

namespace Glossary.Application.Authors.Commands.Login;

public sealed class LoginAuthorCommandValidator : AbstractValidator<LoginAuthorCommand>
{
    public LoginAuthorCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Email must be valid.");

        RuleFor(command => command.Password)
            .NotEmpty()
            .WithMessage("Password is required.");
    }
}
