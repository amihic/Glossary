using Glossary.Application.DTOs;
using MediatR;

namespace Glossary.Application.Queries;

public sealed record GetPublishedGlossaryTermsQuery : IRequest<IReadOnlyList<GlossaryTermDto>>;
