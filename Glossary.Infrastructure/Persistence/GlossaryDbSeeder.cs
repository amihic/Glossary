
using Glossary.Domain.Entities;
using Glossary.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Glossary.Application.Abstractions.Security;
using System.Security.Cryptography;

namespace Glossary.Infrastructure.Persistence.Seeding;

public sealed class GlossaryDbSeeder
{
    private readonly GlossaryDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;

    public GlossaryDbSeeder(GlossaryDbContext dbContext, IPasswordHasher passwordHasher)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
    }


    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var systemAuthorEmail = "systemseed@glossary.com";

        var author = await _dbContext.Authors
            .FirstOrDefaultAsync(
                author => author.Email == systemAuthorEmail,
                cancellationToken);

        if (author is null)
        {
            var randomPassword = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
            var passwordHash = _passwordHasher.HashPassword(randomPassword);

            author = Author.Create(systemAuthorEmail, passwordHash);

            _dbContext.Authors.Add(author);

            await _dbContext.SaveChangesAsync(cancellationToken);
        }


        var seedTerms = new[]
            {
            new
            {
                Term = "Application Programming Interface",
                Definition = "An application programming interface (API) defines how software components communicate and exchange data."
            },
            new
            {
                Term = "Dependency Injection",
                Definition = "Dependency injection is a design technique in which an object receives the dependencies it needs from an external component."
            },
            new
            {
                Term = "Object-Oriented Programming",
                Definition = "Object-oriented programming is a programming paradigm based on objects that combine data and behavior."
            }
        };

        foreach (var seedTerm in seedTerms)
        {
            var alreadyExists = await _dbContext.GlossaryTerms
                .AnyAsync(
                    term => term.Term == seedTerm.Term,
                    cancellationToken);

            if (alreadyExists)
            {
                continue;
            }

            var term = GlossaryTerm.Create(
                seedTerm.Term,
                seedTerm.Definition,
                author.Id);

            term.Publish();

            _dbContext.GlossaryTerms.Add(term);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

}
