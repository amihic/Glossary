using Glossary.Application.Abstractions;
using Glossary.Application.Abstractions.Security;
using Glossary.Application.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Glossary.Application.Commands.Update;

public sealed class UpdateGlossaryTermCommandHandler : IRequestHandler<UpdateGlossaryTermCommand>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUser _currentUser;

    public UpdateGlossaryTermCommandHandler(IApplicationDbContext dbContext, ICurrentUser currentUser)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
    }

    public async Task Handle(UpdateGlossaryTermCommand request, CancellationToken cancellationToken)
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

        glossaryTerm.Update(request.Term, request.Definition);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}