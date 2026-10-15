using Glossary.Application.Abstractions.Persistence;
using Glossary.Application.Abstractions.Security;
using Glossary.Domain.Exceptions;
using MediatR;

namespace Glossary.Application.GlossaryTerms.Commands.Update;

public sealed class UpdateGlossaryTermCommandHandler : IRequestHandler<UpdateGlossaryTermCommand>
{
    private readonly IGlossaryTermRepository _repository;
    private readonly ICurrentUser _currentUser;

    public UpdateGlossaryTermCommandHandler(IGlossaryTermRepository repository, ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task Handle(UpdateGlossaryTermCommand request, CancellationToken cancellationToken)
    {
        var glossaryTerm = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (glossaryTerm is null)
        {
            throw new KeyNotFoundException("Glossary term was not found.");
        }

        if (glossaryTerm.CreatedByUserId != _currentUser.UserId)
        {
            throw new UnauthorizedAccessException("You are not allowed to modify this term.");
        }

        glossaryTerm.Update(request.Term, request.Definition);

        await _repository.UpdateAsync(glossaryTerm, cancellationToken);
    }
}