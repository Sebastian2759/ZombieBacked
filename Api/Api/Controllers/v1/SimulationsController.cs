using Application.UseCases.Simulations.GetAllSimulations;
using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(Policy = "DefensorPolicy")]
public class SimulationsController(IMediator mediator) : ApiControllerBase
{

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => ToResult(await mediator.Send(new GetAllSimulationsRequest(), ct));
}
