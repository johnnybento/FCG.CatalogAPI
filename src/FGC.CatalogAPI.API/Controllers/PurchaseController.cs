using FGC.CatalogAPI.Application.Games.Commands.PurchaseGame;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FGC.CatalogAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PurchaseController : ControllerBase
{
    private readonly ISender _mediator;

    public PurchaseController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(PurchaseQueuedDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<PurchaseQueuedDto>> Purchase(
        [FromBody] PurchaseRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new PurchaseGameCommand(request.UserId, request.GameId),
            cancellationToken);

        return Ok(result);
    }
}

public record PurchaseRequest(Guid UserId, Guid GameId);
