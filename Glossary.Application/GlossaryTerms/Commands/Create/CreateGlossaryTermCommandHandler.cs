using Glossary.Application.Abstractions.Persistence;
using Glossary.Application.Abstractions.Security;
using Glossary.Domain.Entities;
using MediatR;

namespace Glossary.Application.GlossaryTerms.Commands.Create;

public sealed class CreateGlossaryTermCommandHandler : IRequestHandler<CreateGlossaryTermCommand, Guid>
{
    private readonly IGlossaryTermRepository _repository;
    private readonly ICurrentUser _currentUser;

    public CreateGlossaryTermCommandHandler(IGlossaryTermRepository repository, ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task<Guid> Handle(CreateGlossaryTermCommand request, CancellationToken cancellationToken)
    {
        var glossaryTerm = GlossaryTerm.Create(
            request.Term,
            request.Definition,
            _currentUser.UserId);

        await _repository.AddAsync(
            glossaryTerm,
            cancellationToken);

        return glossaryTerm.Id;
    }
}