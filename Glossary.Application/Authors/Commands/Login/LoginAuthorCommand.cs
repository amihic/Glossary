using MediatR;

namespace Glossary.Application.Authors.Commands.Login;

public sealed record LoginAuthorCommand(string Email, string Password) : IRequest<string>;
