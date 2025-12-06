using Application.Common.Interfaces;
using Application.Home.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmailApiConcept.Controllers;

[ApiController]
[Route("api/email")]
public class EmailController(IMediator mediator) : ControllerBase
{
    [HttpPost("welcome")]
    public async Task<IActionResult> SendWelcome([FromBody] SendWelcomeEmailCommand request)
    {
        await mediator.Send(request);

        return NoContent();
    }
}
