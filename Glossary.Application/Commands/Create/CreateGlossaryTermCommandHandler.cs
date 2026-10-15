using Glossary.Application.Abstractions;
using Glossary.Application.Abstractions.Security;
using Glossary.Domain.Entities;
using Glossary.Domain.Exceptions;
using MediatR;

namespace Glossary.Application.Commands.Create;

public sealed class CreateGlossaryTermCommandHandler : IRequestHandler<CreateGlossaryTermCommand, Guid>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUser _currentUser;

    public CreateGlossaryTermCommandHandler(IApplicationDbContext dbContext, ICurrentUser currentUser)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
    }

    public async Task<Guid> Handle(CreateGlossaryTermCommand request, CancellationToken cancellationToken)
    {
        var term = request.Term?.Trim();
        var definition = request.Definition?.Trim();
        var createdByUserId = _currentUser.UserId;

        if (string.IsNullOrWhiteSpace(term))
        {
            throw new DomainException("Term cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(definition))
        {
            throw new DomainException("Definition cannot be empty.");
        }

        if (createdByUserId == Guid.Empty)
        {
            throw new DomainException("Creator ID cannot be empty.");
        }

        var glossaryTerm = new GlossaryTerm(
            term,
            definition,
            createdByUserId);

        await _dbContext.GlossaryTerms.AddAsync(glossaryTerm, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return glossaryTerm.Id;
    }
}