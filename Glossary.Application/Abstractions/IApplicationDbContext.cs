using Glossary.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Glossary.Application.Abstractions;

public interface IApplicationDbContext
{
    DbSet<GlossaryTerm> GlossaryTerms { get; }

    DbSet<Author> Authors { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}