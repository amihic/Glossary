using MediatR;

namespace Glossary.Application.Commands.Login;

public sealed record LoginAuthorCommand(string Email, string Password) : IRequest<string>;
