using MediatR;

namespace Glossary.Application.Authors.Commands.Register;

public sealed record RegisterAuthorCommand(string Email, string Password) : IRequest<Guid>;
