namespace FGC.CatalogAPI.Application.Library.DTOs;

public record UserLibraryItemDto(
    Guid Id,
    Guid GameId,
    string Title,
    string Description,
    decimal Price,
    DateTime PurchasedAt);
