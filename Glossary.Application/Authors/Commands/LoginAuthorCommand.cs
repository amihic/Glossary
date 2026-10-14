
using MediatR;

namespace Glossary.Application.Authors.Commands;

public sealed record LoginAuthorCommand(string Email, string Password) : IRequest<string>;
