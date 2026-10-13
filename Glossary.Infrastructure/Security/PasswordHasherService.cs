
using Glossary.Application.Abstractions.Security;
using Glossary.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Glossary.Infrastructure.Security;

public class PasswordHasherService : IPasswordHasher
{
    private readonly PasswordHasher<Author> _passwordHasher = new();

    public string HashPassword(string password)
    {
        var author = Author.Create(
            "temporary@example.com",
            "temporary-hash");

        return _passwordHasher.HashPassword(author, password);
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        var author = Author.Create(
            "temporary@example.com",
            passwordHash);

        var result = _passwordHasher.VerifyHashedPassword(
            author,
            passwordHash,
            password);

        return result != PasswordVerificationResult.Failed;
    }
}
