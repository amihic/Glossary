using MediatR;

namespace Glossary.Application.Commands.Create;

public sealed record CreateGlossaryTermCommand(string Term, string Definition) : IRequest<Guid>;