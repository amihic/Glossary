
using Glossary.Application.Abstractions.Persistence;
using Glossary.Application.GlossaryTerms.DTOs;
using MediatR;

namespace Glossary.Application.GlossaryTerms.Queries;

public sealed class GetPublishedGlossaryTermsQueryHandler : IRequestHandler<GetPublishedGlossaryTermsQuery, IReadOnlyList<GlossaryTermDto>>
{
    private readonly IGlossaryTermRepository _repository;

    public GetPublishedGlossaryTermsQueryHandler(IGlossaryTermRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<GlossaryTermDto>> Handle(GetPublishedGlossaryTermsQuery request, CancellationToken cancellationToken)
    {
        var glossaryTerms = await _repository.GetPublishedAsync(cancellationToken);

        return glossaryTerms
            .Select(term => new GlossaryTermDto(
                term.Id,
                term.Term,
                term.Definition))
            .ToList();
    }
}
