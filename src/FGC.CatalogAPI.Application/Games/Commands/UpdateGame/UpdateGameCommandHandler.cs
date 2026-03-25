using FGC.CatalogAPI.Domain.Exceptions;
using FGC.CatalogAPI.Domain.Repositories;
using MediatR;

namespace FGC.CatalogAPI.Application.Games.Commands.UpdateGame;

public class UpdateGameCommandHandler : IRequestHandler<UpdateGameCommand, Unit>
{
    private readonly IGameRepository _games;

    public UpdateGameCommandHandler(IGameRepository games)
    {
        _games = games;
    }

    public async Task<Unit> Handle(UpdateGameCommand request, CancellationToken cancellationToken)
    {
        var game = await _games.GetByIdTrackedAsync(request.Id, cancellationToken);
        if (game is null)
            throw new DomainException("Game not found.");

        var title = request.Title.Trim();
        if (await _games.TitleExistsAsync(title, request.Id, cancellationToken))
            throw new DomainException("A game with this title already exists.");

        game.Update(title, request.Description, request.Price);
        await _games.UpdateAsync(game, cancellationToken);

        return Unit.Value;
    }
}
