using MediatR;

namespace Glossary.Application.GlossaryTerms.Commands;

public sealed record PublishGlossaryTermCommand(Guid Id) : IRequest;