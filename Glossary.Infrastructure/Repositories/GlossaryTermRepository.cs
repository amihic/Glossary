using Glossary.Application.Abstractions.Persistence;
using Glossary.Domain.Entities;
using Glossary.Domain.Enums;
using Glossary.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Glossary.Infrastructure.Repositories;

public class GlossaryTermRepository : IGlossaryTermRepository
{
    private readonly GlossaryDbContext _context;

    public GlossaryTermRepository(GlossaryDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(GlossaryTerm glossaryTerm, CancellationToken cancellationToken)
    {
        await _context.GlossaryTerms.AddAsync(
            glossaryTerm,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<GlossaryTerm>> GetPublishedAsync(CancellationToken cancellationToken)
    {
        return await _context.GlossaryTerms
            .AsNoTracking()
            .Where(term => term.Status == GlossaryStatus.Published)
            .OrderBy(term => term.Term)
            .ToListAsync(cancellationToken);
    }

    public async Task<GlossaryTerm?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.GlossaryTerms
            .FirstOrDefaultAsync(
                term => term.Id == id,
                cancellationToken);
    }

    public async Task UpdateAsync(GlossaryTerm glossaryTerm, CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
