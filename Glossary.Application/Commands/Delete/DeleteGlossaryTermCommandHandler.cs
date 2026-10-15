using Glossary.Application.Abstractions;
using Glossary.Application.Abstractions.Security;
using Glossary.Application.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Glossary.Application.Commands.Delete;

public sealed class DeleteGlossaryTermCommandHandler : IRequestHandler<DeleteGlossaryTermCommand>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUser _currentUser;

    public DeleteGlossaryTermCommandHandler(IApplicationDbContext dbContext, ICurrentUser currentUser)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
    }

    public async Task Handle(DeleteGlossaryTermCommand request, CancellationToken cancellationToken)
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

        glossaryTerm.MarkAsDeleted();

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}