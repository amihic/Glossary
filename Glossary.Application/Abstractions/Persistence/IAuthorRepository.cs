
using Glossary.Domain.Entities;

namespace Glossary.Application.Abstractions.Persistence;

public interface IAuthorRepository
{
    Task<Author?> GetByEmailAsync(string email, CancellationToken cancellationToken);

    Task AddAsync(Author author, CancellationToken cancellationToken);
}
