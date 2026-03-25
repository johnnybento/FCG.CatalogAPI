using FGC.CatalogAPI.Application.Abstractions;
using FGC.IntegrationEvents;
using FGC.CatalogAPI.Domain.Exceptions;
using FGC.CatalogAPI.Domain.Repositories;
using MediatR;

namespace FGC.CatalogAPI.Application.Games.Commands.PurchaseGame;

public class PurchaseGameCommandHandler : IRequestHandler<PurchaseGameCommand, PurchaseQueuedDto>
{
    private readonly IGameRepository _games;
    private readonly IIntegrationEventPublisher _events;

    public PurchaseGameCommandHandler(IGameRepository games, IIntegrationEventPublisher events)
    {
        _games = games;
        _events = events;
    }

    public async Task<PurchaseQueuedDto> Handle(PurchaseGameCommand request, CancellationToken cancellationToken)
    {
        var game = await _games.GetByIdAsync(request.GameId);
        if (game is null)
            throw new DomainException("Game not found.");

        await _events.PublishAsync(
            new OrderPlacedEvent(request.UserId, request.GameId, game.Price),
            cancellationToken);

        return new PurchaseQueuedDto(
            "Order placed. Awaiting payment confirmation.",
            request.UserId,
            request.GameId,
            game.Price);
    }
}
