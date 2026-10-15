using Glossary.Application.Abstractions.Persistence;
using Glossary.Application.Abstractions.Security;
using Glossary.Domain.Entities;
using MediatR;

namespace Glossary.Application.Authors.Commands.Register;

public sealed class RegisterAuthorCommandHandler : IRequestHandler<RegisterAuthorCommand, Guid>
{
    private readonly IAuthorRepository _authorRepository;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterAuthorCommandHandler(IAuthorRepository authorRepository, IPasswordHasher passwordHasher)
    {
        _authorRepository = authorRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<Guid> Handle(RegisterAuthorCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var existingAuthor = await _authorRepository.GetByEmailAsync(email, cancellationToken);

        if (existingAuthor is not null)
        {
            throw new InvalidOperationException("An author with this email already exists.");
        }

        var passwordHash = _passwordHasher.HashPassword(request.Password);

        var author = Author.Create(email, passwordHash);

        await _authorRepository.AddAsync(author, cancellationToken);

        return author.Id;
    }
}
