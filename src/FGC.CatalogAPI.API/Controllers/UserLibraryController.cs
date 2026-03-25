using FGC.CatalogAPI.Application.Library.DTOs;
using FGC.CatalogAPI.Application.Library.Queries.GetUserLibrary;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FGC.CatalogAPI.API.Controllers;

[ApiController]
[Route("api/users/{userId:guid}/library")]
public class UserLibraryController : ControllerBase
{
    private readonly ISender _mediator;

    public UserLibraryController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<UserLibraryItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UserLibraryItemDto>>> GetLibrary(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetUserLibraryQuery(userId), cancellationToken);
        return Ok(result);
    }
}
