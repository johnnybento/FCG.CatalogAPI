namespace FGC.IntegrationEvents;

public record OrderPlacedEvent(Guid UserId, Guid GameId, decimal Price);
