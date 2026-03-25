using Application.UseCases.Zombies.GetAllZombies;
using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(Policy = "DefensorPolicy")]
public class ZombiesController(IMediator mediator) : ApiControllerBase
{

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => ToResult(await mediator.Send(new GetAllZombiesRequest(), ct));
}
