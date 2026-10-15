
using FluentValidation;

namespace Glossary.Application.GlossaryTerms.Commands.Publish;

public sealed class PublishGlossaryTermCommandValidator : AbstractValidator<PublishGlossaryTermCommand>
{
    public PublishGlossaryTermCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotEmpty()
            .WithMessage("Term ID is required.");
    }
}
