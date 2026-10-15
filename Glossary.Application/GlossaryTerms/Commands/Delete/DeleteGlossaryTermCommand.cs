using MediatR;

namespace Glossary.Application.GlossaryTerms.Commands.Delete;

public sealed record DeleteGlossaryTermCommand(Guid Id) : IRequest;