using MediatR;

namespace Glossary.Application.GlossaryTerms.Commands.Archive;

public sealed record ArchiveGlossaryTermCommand(Guid Id) : IRequest;