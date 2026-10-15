
using FluentValidation;

namespace Glossary.Application.GlossaryTerms.Commands.Archive;

public sealed class ArchiveGlossaryTermCommandValidator : AbstractValidator<ArchiveGlossaryTermCommand>
{
    public ArchiveGlossaryTermCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotEmpty()
            .WithMessage("Term ID is required.");
    }
}
