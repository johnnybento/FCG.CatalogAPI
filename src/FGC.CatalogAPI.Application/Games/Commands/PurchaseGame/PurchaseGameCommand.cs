using MediatR;

namespace FGC.CatalogAPI.Application.Games.Commands.PurchaseGame;

public record PurchaseGameCommand(Guid UserId, Guid GameId) : IRequest<PurchaseQueuedDto>;

public record PurchaseQueuedDto(string Message, Guid UserId, Guid GameId, decimal Price);
