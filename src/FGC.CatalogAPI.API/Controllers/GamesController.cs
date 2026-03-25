using FGC.CatalogAPI.Application.Games.Commands.CreateGame;
using FGC.CatalogAPI.Application.Games.Commands.DeleteGame;
using FGC.CatalogAPI.Application.Games.Commands.UpdateGame;
using FGC.CatalogAPI.Application.Games.DTOs;
using FGC.CatalogAPI.Application.Games.Queries.GetAllGames;
using FGC.CatalogAPI.Application.Games.Queries.GetGameById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FGC.CatalogAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GamesController : ControllerBase
{
    private readonly ISender _mediator;

    public GamesController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<GameDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<GameDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllGamesQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(GameDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GameDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetGameByIdQuery(id), cancellationToken);
        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(GameCreatedDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<GameCreatedDto>> Create(
        [FromBody] CreateGameRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new CreateGameCommand(request.Title, request.Description, request.Price),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateGameRequest request,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(
            new UpdateGameCommand(id, request.Title, request.Description, request.Price),
            cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteGameCommand(id), cancellationToken);
        return NoContent();
    }
}

public record CreateGameRequest(string Title, string? Description, decimal Price);

public record UpdateGameRequest(string Title, string? Description, decimal Price);
