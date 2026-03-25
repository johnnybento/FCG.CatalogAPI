using FGC.CatalogAPI.Domain.Exceptions;
using FGC.CatalogAPI.Domain.Repositories;
using MediatR;

namespace FGC.CatalogAPI.Application.Games.Commands.DeleteGame;

public class DeleteGameCommandHandler : IRequestHandler<DeleteGameCommand, Unit>
{
    private readonly IGameRepository _games;

    public DeleteGameCommandHandler(IGameRepository games)
    {
        _games = games;
    }

    public async Task<Unit> Handle(DeleteGameCommand request, CancellationToken cancellationToken)
    {
        var game = await _games.GetByIdTrackedAsync(request.Id, cancellationToken);
        if (game is null)
            throw new DomainException("Game not found.");

        if (await _games.IsReferencedInLibraryAsync(request.Id, cancellationToken))
            throw new DomainException("Cannot delete a game that exists in user libraries.");

        await _games.DeleteAsync(game, cancellationToken);
        return Unit.Value;
    }
}
