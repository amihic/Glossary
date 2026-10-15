using MediatR;

namespace Glossary.Application.Commands.Update;

public sealed record UpdateGlossaryTermCommand(Guid Id, string Term, string Definition) : IRequest;