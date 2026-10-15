using MediatR;

namespace Glossary.Application.GlossaryTerms.Commands.Update;

public sealed record UpdateGlossaryTermCommand(Guid Id, string Term, string Definition) : IRequest;