using FluentValidation;

namespace Glossary.Application.Commands.Archive;

public sealed class ArchiveGlossaryTermCommandValidator : AbstractValidator<ArchiveGlossaryTermCommand>
{
    public ArchiveGlossaryTermCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotEmpty()
            .WithMessage("Term ID is required.");
    }
}
