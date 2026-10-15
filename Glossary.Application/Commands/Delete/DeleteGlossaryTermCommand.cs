using MediatR;

namespace Glossary.Application.Commands.Delete;

public sealed record DeleteGlossaryTermCommand(Guid Id) : IRequest;