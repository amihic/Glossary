using MediatR;

namespace Glossary.Application.Commands.Archive;

public sealed record ArchiveGlossaryTermCommand(Guid Id) : IRequest;