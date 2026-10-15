using MediatR;

namespace Glossary.Application.GlossaryTerms.Commands.Publish;

public sealed record PublishGlossaryTermCommand(Guid Id) : IRequest;