using MediatR;

namespace Glossary.Application.GlossaryTerms.Commands;

public sealed record DeleteGlossaryTermCommand(Guid Id) : IRequest;