using FGC.CatalogAPI.Domain.Common;
using FGC.CatalogAPI.Domain.Exceptions;

namespace FGC.CatalogAPI.Domain.Entities;

public class Game : EntityBase<Guid>
{
    public string Title { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public decimal Price { get; private set; }

    private Game()
    {
    }

    public static Game Create(string title, string? description, decimal price)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Title is required.");
        if (price < 0)
            throw new DomainException("Price cannot be negative.");

        return new Game
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = description?.Trim() ?? string.Empty,
            Price = price
        };
    }

    public void Update(string title, string? description, decimal price)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Title is required.");
        if (price < 0)
            throw new DomainException("Price cannot be negative.");

        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
        Price = price;
    }
}
