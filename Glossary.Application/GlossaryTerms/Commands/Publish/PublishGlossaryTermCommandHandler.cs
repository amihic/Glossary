using Glossary.Application.Abstractions.Persistence;
using Glossary.Application.Abstractions.Security;
using MediatR;

namespace Glossary.Application.GlossaryTerms.Commands.Publish;

public sealed class PublishGlossaryTermCommandHandler : IRequestHandler<PublishGlossaryTermCommand>
{
    private readonly IGlossaryTermRepository _repository;
    private readonly ICurrentUser _currentUser;

    public PublishGlossaryTermCommandHandler(IGlossaryTermRepository repository, ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task Handle(PublishGlossaryTermCommand request, CancellationToken cancellationToken)
    {
        var glossaryTerm = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (glossaryTerm is null)
        {
            throw new KeyNotFoundException("Glossary term was not found.");
        }

        if (glossaryTerm.CreatedByUserId != _currentUser.UserId)
        {
            throw new UnauthorizedAccessException("You are not allowed to publish this term.");
        }

        glossaryTerm.Publish();

        await _repository.UpdateAsync(glossaryTerm, cancellationToken);
    }
}