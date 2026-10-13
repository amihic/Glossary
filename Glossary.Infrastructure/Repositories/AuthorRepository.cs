
using Glossary.Application.Abstractions.Persistence;
using Glossary.Domain.Entities;
using Glossary.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Glossary.Infrastructure.Repositories;

public class AuthorRepository : IAuthorRepository
{
    private readonly GlossaryDbContext _context;

    public AuthorRepository(GlossaryDbContext context)
    {
        _context = context;
    }

    public async Task<Author?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await _context.Authors
            .AsNoTracking()
            .FirstOrDefaultAsync(
                author => author.Email == email,
                cancellationToken);
    }

    public async Task AddAsync(Author author, CancellationToken cancellationToken)
    {
        await _context.Authors.AddAsync(
            author,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
