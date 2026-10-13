using Glossary.Application.Abstractions.Persistence;
using Glossary.Domain.Entities;
using Glossary.Infrastructure.Persistence;

namespace Glossary.Infrastructure.Repositories;

public class GlossaryTermRepository : IGlossaryTermRepository
{
    private readonly GlossaryDbContext _context;

    public GlossaryTermRepository(GlossaryDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        GlossaryTerm glossaryTerm,
        CancellationToken cancellationToken)
    {
        await _context.GlossaryTerms.AddAsync(
            glossaryTerm,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
