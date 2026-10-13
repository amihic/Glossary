
using Glossary.Api.Contracts.Authors;
using Glossary.Application.Authors.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Glossary.Api.Controllers;

[ApiController]
[Route("api/authors")]
public class AuthorsController : ControllerBase
{
    private readonly ISender _sender;

    public AuthorsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(RegisterAuthorRequest request, CancellationToken cancellationToken)
    {
        var authorId = await _sender.Send(
            new RegisterAuthorCommand(
                request.Email,
                request.Password),
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created,
            new { Id = authorId });
    }
}
