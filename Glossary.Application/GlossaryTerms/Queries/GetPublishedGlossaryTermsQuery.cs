
using Glossary.Application.GlossaryTerms.DTOs;
using MediatR;

namespace Glossary.Application.GlossaryTerms.Queries;

public sealed record GetPublishedGlossaryTermsQuery : IRequest<IReadOnlyList<GlossaryTermDto>>;
