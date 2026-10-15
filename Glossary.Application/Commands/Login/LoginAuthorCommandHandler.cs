using Glossary.Application.Abstractions;
using Glossary.Application.Abstractions.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Glossary.Application.Commands.Login;

public sealed class LoginAuthorCommandHandler : IRequestHandler<LoginAuthorCommand, string>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public LoginAuthorCommandHandler(IApplicationDbContext dbContext, IPasswordHasher passwordHasher, IJwtTokenGenerator jwtTokenGenerator)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<string> Handle(LoginAuthorCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var author = await _dbContext.Authors
            .FirstOrDefaultAsync(
                author => author.Email == email,
                cancellationToken);

        if (author is null)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var isPasswordValid = _passwordHasher.VerifyPassword(
            request.Password,
            author.PasswordHash);

        if (!isPasswordValid)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        return _jwtTokenGenerator.GenerateToken(author.Id, author.Email);
    }
}