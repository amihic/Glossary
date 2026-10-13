using Glossary.Application.GlossaryTerms.DTOs;
using Glossary.Application.GlossaryTerms.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Glossary.Api.Controllers;

[ApiController]
[Route("api/glossary-terms")]
public class GlossaryTermsController : ControllerBase
{
    private readonly ISender _sender;

    public GlossaryTermsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<GlossaryTermDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<GlossaryTermDto>>> GetPublished(CancellationToken cancellationToken)
    {
        var terms = await _sender.Send(new GetPublishedGlossaryTermsQuery(), cancellationToken);

        return Ok(terms);
    }
}