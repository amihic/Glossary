using FluentValidation;

namespace Glossary.Application.Commands.Delete;

public sealed class DeleteGlossaryTermCommandValidator : AbstractValidator<DeleteGlossaryTermCommand>
{
    public DeleteGlossaryTermCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotEmpty()
            .WithMessage("Term ID is required.");
    }
}
