namespace FGC.CatalogAPI.Application.Games.DTOs;

public record GameDto(Guid Id, string Title, string Description, decimal Price);
