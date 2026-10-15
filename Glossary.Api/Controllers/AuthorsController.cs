
using Glossary.Api.Contracts.Authors;
using Glossary.Application.Authors.Commands;
using Glossary.Application.Authors.Commands.Login;
using Glossary.Application.Authors.Commands.Register;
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


    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginAuthorRequest request, CancellationToken cancellationToken)
    {
        var token = await _sender.Send(
            new LoginAuthorCommand(
                request.Email,
                request.Password),
            cancellationToken);

        return Ok(new { AccessToken = token });
    }

}
