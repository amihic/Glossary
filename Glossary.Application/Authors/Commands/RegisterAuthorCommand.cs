
using MediatR;

namespace Glossary.Application.Authors.Commands;

public sealed record RegisterAuthorCommand(string Email, string Password) : IRequest<Guid>;
