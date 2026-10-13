
using Glossary.Application.Abstractions.Persistence;
using Glossary.Domain.Entities;
using MediatR;

namespace Glossary.Application.GlossaryTerms.Commands;

public sealed class CreateGlossaryTermCommandHandler : IRequestHandler<CreateGlossaryTermCommand, Guid>
{
    private readonly IGlossaryTermRepository _repository;

    public CreateGlossaryTermCommandHandler(IGlossaryTermRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(CreateGlossaryTermCommand request, CancellationToken cancellationToken)
    {
        var glossaryTerm = GlossaryTerm.Create(
            request.Term,
            request.Definition,
            request.CreatedByUserId);

        await _repository.AddAsync(
            glossaryTerm,
            cancellationToken);

        return glossaryTerm.Id;
    }
}
