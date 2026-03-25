namespace FGC.CatalogAPI.Domain.Common;

public abstract class EntityBase<TId> : IEntity<TId>
{
    public TId Id { get; protected set; } = default!;

    protected EntityBase()
    {
    }

    protected EntityBase(TId id)
    {
        Id = id;
    }
}
