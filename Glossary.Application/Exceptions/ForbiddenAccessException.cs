namespace Glossary.Application.Exceptions;

public sealed class ForbiddenAccessException : Exception
{
    public ForbiddenAccessException() : base("You are not allowed to perform this operation.")
    {
    }
}