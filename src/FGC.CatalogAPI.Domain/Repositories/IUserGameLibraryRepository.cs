using FGC.CatalogAPI.Domain.Entities;

namespace FGC.CatalogAPI.Domain.Repositories;

public interface IUserGameLibraryRepository
{
    Task<IReadOnlyList<UserGameLibrary>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(Guid userId, Guid gameId, CancellationToken cancellationToken);
    Task AddAsync(UserGameLibrary entry, CancellationToken cancellationToken);
}
