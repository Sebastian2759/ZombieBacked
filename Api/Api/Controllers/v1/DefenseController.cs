using Application.UseCases.Defense.GetOptimalStrategy;
using Application.UseCases.Defenses.GetRanking;
using Application.UseCases.Defenses.RecordDefenses;
using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(Policy = "DefensorPolicy")]
public class DefenseController(IMediator mediator) : ApiControllerBase
{
    [HttpGet("optimal-strategy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOptimalStrategy([FromQuery] int bullets, [FromQuery] int secondsAvailable,
        CancellationToken ct)
    => ToResult(await mediator.Send(new GetOptimalStrategyRequest { Bulletes = bullets, SecondsAvaliable = secondsAvailable }, ct));


    [HttpPost("record")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RecordDefense([FromQuery] RecordDefensesRequest request,
        CancellationToken ct)
        => ToResult(await mediator.Send(request, ct));



    [HttpGet("ranking")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRanking([FromQuery] int top = 10, CancellationToken ct = default)
        => ToResult(await mediator.Send(new GetRankingRequest { Top = top }, ct));  
}