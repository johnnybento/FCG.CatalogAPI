using FGC.CatalogAPI.Domain.Entities;
using FGC.CatalogAPI.Domain.Repositories;
using FGC.CatalogAPI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FGC.CatalogAPI.Infrastructure.Repositories;

public class GameRepository : IGameRepository
{
    private readonly CatalogDbContext _db;

    public GameRepository(CatalogDbContext db)
    {
        _db = db;
    }

    public async Task<Game?> GetByIdAsync(Guid id)
    {
        return await _db.Games.AsNoTracking().FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<Game?> GetByIdTrackedAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _db.Games.FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Game>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _db.Games
            .AsNoTracking()
            .OrderBy(g => g.Title)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Game entity)
    {
        await _db.Games.AddAsync(entity);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Game game, CancellationToken cancellationToken)
    {
        _db.Games.Update(game);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Game game, CancellationToken cancellationToken)
    {
        _db.Games.Remove(game);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> TitleExistsAsync(string title, Guid? excludeId, CancellationToken cancellationToken)
    {
        var query = _db.Games.AsNoTracking().Where(g => g.Title == title);
        if (excludeId.HasValue)
            query = query.Where(g => g.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public Task<bool> IsReferencedInLibraryAsync(Guid gameId, CancellationToken cancellationToken)
    {
        return _db.UserGameLibraries.AsNoTracking()
            .AnyAsync(x => x.GameId == gameId, cancellationToken);
    }
}
