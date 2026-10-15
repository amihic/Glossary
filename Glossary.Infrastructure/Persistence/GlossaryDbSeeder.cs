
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
                Term = "abyssal plain",
                Definition = "The ocean floor offshore from the continental margin, usually very flat with a slight slope."
            },
            new
            {
                Term = "accrete",
                Definition = "v. To add terranes (small land masses or pieces of crust) to another, usually larger, land mass."
            },
            new
            {
                Term = "alkaline",
                Definition = "Term pertaining to a highly basic, as opposed to acidic, substance. For example, hydroxide or carbonate of sodium or potassium."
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
