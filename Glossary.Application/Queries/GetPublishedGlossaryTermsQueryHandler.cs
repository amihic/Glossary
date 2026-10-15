using Glossary.Application.Abstractions;
using Glossary.Application.DTOs;
using Glossary.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Glossary.Application.Queries;

public sealed class GetPublishedGlossaryTermsQueryHandler : IRequestHandler<GetPublishedGlossaryTermsQuery, IReadOnlyList<GlossaryTermDto>>
{
    private readonly IApplicationDbContext _dbContext;

    public GetPublishedGlossaryTermsQueryHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<GlossaryTermDto>> Handle(GetPublishedGlossaryTermsQuery request, CancellationToken cancellationToken)
    {
        return await _dbContext.GlossaryTerms
            .AsNoTracking()
            .Where(term => term.Status == GlossaryStatus.Published)
            .OrderBy(term => term.Term)
            .Select(term => new GlossaryTermDto(
                term.Id,
                term.Term,
                term.Definition))
            .ToListAsync(cancellationToken);
    }
}