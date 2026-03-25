using FGC.CatalogAPI.Application.Games.DTOs;
using FGC.CatalogAPI.Domain.Repositories;
using MediatR;

namespace FGC.CatalogAPI.Application.Games.Queries.GetAllGames;

public class GetAllGamesQueryHandler : IRequestHandler<GetAllGamesQuery, IReadOnlyList<GameDto>>
{
    private readonly IGameRepository _games;

    public GetAllGamesQueryHandler(IGameRepository games)
    {
        _games = games;
    }

    public async Task<IReadOnlyList<GameDto>> Handle(GetAllGamesQuery request, CancellationToken cancellationToken)
    {
        var list = await _games.GetAllAsync(cancellationToken);
        return list.Select(g => new GameDto(g.Id, g.Title, g.Description, g.Price)).ToList();
    }
}
