using Glossary.Application.Abstractions.Persistence;
using Glossary.Application.Abstractions.Security;
using MediatR;

namespace Glossary.Application.Authors.Commands.Login;

public sealed class LoginAuthorCommandHandler : IRequestHandler<LoginAuthorCommand, string>
{
    private readonly IAuthorRepository _authorRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public LoginAuthorCommandHandler(IAuthorRepository authorRepository, IPasswordHasher passwordHasher, IJwtTokenGenerator jwtTokenGenerator)
    {
        _authorRepository = authorRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<string> Handle(LoginAuthorCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var author = await _authorRepository.GetByEmailAsync(email, cancellationToken);

        if (author is null)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var isPasswordValid = _passwordHasher.VerifyPassword(request.Password, author.PasswordHash);

        if (!isPasswordValid)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        return _jwtTokenGenerator.GenerateToken(author.Id, author.Email);
    }
}
