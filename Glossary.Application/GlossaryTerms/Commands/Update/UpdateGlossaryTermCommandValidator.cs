
using FluentValidation;

namespace Glossary.Application.GlossaryTerms.Commands.Update;

public sealed class UpdateGlossaryTermCommandValidator : AbstractValidator<UpdateGlossaryTermCommand>
{
    public UpdateGlossaryTermCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotEmpty()
            .WithMessage("Term ID is required.");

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
