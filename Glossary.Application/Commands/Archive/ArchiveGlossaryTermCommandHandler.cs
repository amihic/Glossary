using Glossary.Application.Abstractions;
using Glossary.Application.Abstractions.Security;
using Glossary.Application.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Glossary.Application.Commands.Archive;

public sealed class ArchiveGlossaryTermCommandHandler : IRequestHandler<ArchiveGlossaryTermCommand>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUser _currentUser;

    public ArchiveGlossaryTermCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUser currentUser)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
    }

    public async Task Handle(ArchiveGlossaryTermCommand request, CancellationToken cancellationToken)
    {
        var glossaryTerm = await _dbContext.GlossaryTerms
            .FirstOrDefaultAsync(
                term => term.Id == request.Id,
                cancellationToken);

        if (glossaryTerm is null)
        {
            throw new KeyNotFoundException("Glossary term was not found.");
        }

        if (glossaryTerm.CreatedByUserId != _currentUser.UserId)
        {
            throw new ForbiddenAccessException();
        }

        glossaryTerm.Archive();

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}