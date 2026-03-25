using FGC.CatalogAPI.Domain.Entities;
using FGC.CatalogAPI.Domain.Repositories;
using FGC.CatalogAPI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FGC.CatalogAPI.Infrastructure.Repositories;

public class UserGameLibraryRepository : IUserGameLibraryRepository
{
    private readonly CatalogDbContext _db;

    public UserGameLibraryRepository(CatalogDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<UserGameLibrary>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await _db.UserGameLibraries
            .AsNoTracking()
            .Include(x => x.Game)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.PurchasedAt)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsAsync(Guid userId, Guid gameId, CancellationToken cancellationToken)
    {
        return _db.UserGameLibraries.AsNoTracking()
            .AnyAsync(x => x.UserId == userId && x.GameId == gameId, cancellationToken);
    }

    public async Task AddAsync(UserGameLibrary entry, CancellationToken cancellationToken)
    {
        await _db.UserGameLibraries.AddAsync(entry, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
