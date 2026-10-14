using Glossary.Domain.Entities;

namespace Glossary.Application.Abstractions.Persistence;

public interface IGlossaryTermRepository
{
    Task AddAsync(GlossaryTerm glossaryTerm, CancellationToken cancellationToken);

    Task<IReadOnlyList<GlossaryTerm>> GetPublishedAsync(CancellationToken cancellationToken);

    Task<GlossaryTerm?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task UpdateAsync(GlossaryTerm glossaryTerm, CancellationToken cancellationToken);
}