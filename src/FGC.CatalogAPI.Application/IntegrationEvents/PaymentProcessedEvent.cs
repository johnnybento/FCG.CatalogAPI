namespace FGC.IntegrationEvents;

public record PaymentProcessedEvent(Guid UserId, Guid GameId, bool Approved);
