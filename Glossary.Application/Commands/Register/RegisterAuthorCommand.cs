using MediatR;

namespace Glossary.Application.Commands.Register;

public sealed record RegisterAuthorCommand(string Email, string Password) : IRequest<Guid>;
