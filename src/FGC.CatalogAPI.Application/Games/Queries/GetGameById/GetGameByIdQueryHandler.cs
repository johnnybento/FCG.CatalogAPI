using FGC.CatalogAPI.Application.Games.DTOs;
using FGC.CatalogAPI.Domain.Repositories;
using MediatR;

namespace FGC.CatalogAPI.Application.Games.Queries.GetGameById;

public class GetGameByIdQueryHandler : IRequestHandler<GetGameByIdQuery, GameDto?>
{
    private readonly IGameRepository _games;

    public GetGameByIdQueryHandler(IGameRepository games)
    {
        _games = games;
    }

    public async Task<GameDto?> Handle(GetGameByIdQuery request, CancellationToken cancellationToken)
    {
        var game = await _games.GetByIdAsync(request.Id);
        if (game is null)
            return null;

        return new GameDto(game.Id, game.Title, game.Description, game.Price);
    }
}
