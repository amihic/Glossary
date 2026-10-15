using Glossary.Application.Abstractions.Persistence;
using Glossary.Application.Abstractions.Security;
using MediatR;

namespace Glossary.Application.GlossaryTerms.Commands.Archive;

public sealed class ArchiveGlossaryTermCommandHandler : IRequestHandler<ArchiveGlossaryTermCommand>
{
    private readonly IGlossaryTermRepository _repository;
    private readonly ICurrentUser _currentUser;

    public ArchiveGlossaryTermCommandHandler(IGlossaryTermRepository repository, ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task Handle(ArchiveGlossaryTermCommand request, CancellationToken cancellationToken)
    {
        var glossaryTerm = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (glossaryTerm is null)
        {
            throw new KeyNotFoundException("Glossary term was not found.");
        }

        if (glossaryTerm.CreatedByUserId != _currentUser.UserId)
        {
            throw new UnauthorizedAccessException("You are not allowed to archive this term.");
        }

        glossaryTerm.Archive();

        await _repository.UpdateAsync(glossaryTerm, cancellationToken);
    }
}