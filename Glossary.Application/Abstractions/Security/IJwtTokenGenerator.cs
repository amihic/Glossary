
namespace Glossary.Application.Abstractions.Security;

public interface IJwtTokenGenerator
{
    string GenerateToken(Guid authorId, string email);
}
