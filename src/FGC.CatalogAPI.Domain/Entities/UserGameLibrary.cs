using FGC.CatalogAPI.Domain.Common;

namespace FGC.CatalogAPI.Domain.Entities;

public class UserGameLibrary : EntityBase<Guid>
{
    public Guid UserId { get; private set; }
    public Guid GameId { get; private set; }
    public DateTime PurchasedAt { get; private set; }
    public Game? Game { get; private set; }

    private UserGameLibrary()
    {
    }

    public static UserGameLibrary Create(Guid userId, Guid gameId, DateTime purchasedAt)
    {
        return new UserGameLibrary
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            GameId = gameId,
            PurchasedAt = purchasedAt
        };
    }
}
