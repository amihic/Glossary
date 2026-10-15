using Glossary.Application.Abstractions;
using Glossary.Application.Abstractions.Security;
using Glossary.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Glossary.Application.Commands.Register;

public sealed class RegisterAuthorCommandHandler : IRequestHandler<RegisterAuthorCommand, Guid>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterAuthorCommandHandler(IApplicationDbContext dbContext, IPasswordHasher passwordHasher)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
    }

    public async Task<Guid> Handle(RegisterAuthorCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
        {
            throw new ArgumentException("Email cannot be empty.");
        }

        var email = request.Email.Trim().ToLowerInvariant();

        var existingAuthor = await _dbContext.Authors
            .FirstOrDefaultAsync(
                author => author.Email == email,
                cancellationToken);

        if (existingAuthor is not null)
        {
            throw new InvalidOperationException("An author with this email already exists.");
        }

        var passwordHash = _passwordHasher.HashPassword(request.Password);

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("Password hash cannot be empty.");
        }

        var author = new Author(email, passwordHash);

        await _dbContext.Authors.AddAsync(author, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return author.Id;
    }
}