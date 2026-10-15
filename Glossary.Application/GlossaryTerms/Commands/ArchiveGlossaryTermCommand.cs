using MediatR;

namespace Glossary.Application.GlossaryTerms.Commands;

public sealed record ArchiveGlossaryTermCommand(Guid Id) : IRequest;