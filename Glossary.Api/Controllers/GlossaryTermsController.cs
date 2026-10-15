using Glossary.Application.GlossaryTerms.DTOs;
using Glossary.Application.GlossaryTerms.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Glossary.Application.GlossaryTerms.Commands;
using Microsoft.AspNetCore.Authorization;
using Glossary.Api.Contracts.GlossaryTerms;
using Glossary.Application.GlossaryTerms.Commands.Update;
using Glossary.Application.GlossaryTerms.Commands.Publish;
using Glossary.Application.GlossaryTerms.Commands.Archive;
using Glossary.Application.GlossaryTerms.Commands.Delete;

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

    [HttpPost]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create(CreateGlossaryTermRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateGlossaryTermCommand(
            request.Term,
            request.Definition);

        var termId = await _sender.Send(command, cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            new { Id = termId });
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Update(Guid id, CreateGlossaryTermRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateGlossaryTermCommand(
            id,
            request.Term,
            request.Definition);

        await _sender.Send(command, cancellationToken);

        return NoContent();
    }

    [HttpPost("{id:guid}/publish")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Publish(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new PublishGlossaryTermCommand(id), cancellationToken);

        return NoContent();
    }

    [HttpPost("{id:guid}/archive")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Archive(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new ArchiveGlossaryTermCommand(id), cancellationToken);

        return NoContent();
    }


    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteGlossaryTermCommand(id), cancellationToken);

        return NoContent();
    }

}