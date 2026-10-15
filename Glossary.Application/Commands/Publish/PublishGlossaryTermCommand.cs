using MediatR;

namespace Glossary.Application.Commands.Publish;

public sealed record PublishGlossaryTermCommand(Guid Id) : IRequest;