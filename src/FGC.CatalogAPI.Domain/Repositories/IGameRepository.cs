using FGC.CatalogAPI.Domain.Entities;

namespace FGC.CatalogAPI.Domain.Repositories;

public interface IGameRepository : IRepository<Game, Guid>
{
    Task<IReadOnlyList<Game>> GetAllAsync(CancellationToken cancellationToken);
    Task<Game?> GetByIdTrackedAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> TitleExistsAsync(string title, Guid? excludeId, CancellationToken cancellationToken);
    Task UpdateAsync(Game game, CancellationToken cancellationToken);
    Task DeleteAsync(Game game, CancellationToken cancellationToken);
    Task<bool> IsReferencedInLibraryAsync(Guid gameId, CancellationToken cancellationToken);
}
