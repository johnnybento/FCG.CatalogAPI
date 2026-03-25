using FGC.CatalogAPI.Domain.Common;

namespace FGC.CatalogAPI.Domain.Repositories;

public interface IRepository<TEntity, TId> where TEntity : IEntity<TId>
{
    Task<TEntity?> GetByIdAsync(TId id);
    Task AddAsync(TEntity entity);
}
