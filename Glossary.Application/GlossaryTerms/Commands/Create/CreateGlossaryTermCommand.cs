using MediatR;

namespace Glossary.Application.GlossaryTerms.Commands;

public sealed record CreateGlossaryTermCommand(string Term, string Definition) : IRequest<Guid>;