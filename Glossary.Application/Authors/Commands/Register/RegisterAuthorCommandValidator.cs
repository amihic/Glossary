
using FluentValidation;

namespace Glossary.Application.Authors.Commands.Register;

public sealed class RegisterAuthorCommandValidator : AbstractValidator<RegisterAuthorCommand>
{
    public RegisterAuthorCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Email must be valid.");

        RuleFor(command => command.Password)
            .NotEmpty()
            .WithMessage("Password is required.")
            .MinimumLength(8)
            .WithMessage("Password must contain at least 8 characters.");
    }
}
