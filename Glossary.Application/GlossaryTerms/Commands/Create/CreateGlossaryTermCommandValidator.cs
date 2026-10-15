
using FluentValidation;

namespace Glossary.Application.GlossaryTerms.Commands.Create;

public sealed class CreateGlossaryTermCommandValidator : AbstractValidator<CreateGlossaryTermCommand>
{
    public CreateGlossaryTermCommandValidator()
    {
        RuleFor(command => command.Term)
            .NotEmpty()
            .WithMessage("Term is required.")
            .MaximumLength(200)
            .WithMessage("Term cannot exceed 200 characters.");

        RuleFor(command => command.Definition)
            .NotEmpty()
            .WithMessage("Definition is required.")
            .MaximumLength(4000)
            .WithMessage("Definition cannot exceed 4000 characters.");
    }
}
