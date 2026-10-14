namespace Glossary.Application.Abstractions.Security;

public interface ICurrentUser
{
    Guid UserId { get; }
}