using MediatR;

namespace Glossary.Application.GlossaryTerms.Commands;

public sealed record UpdateGlossaryTermCommand(Guid Id, string Term, string Definition) : IRequest;