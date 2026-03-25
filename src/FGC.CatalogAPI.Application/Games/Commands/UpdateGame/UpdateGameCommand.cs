using MediatR;

namespace FGC.CatalogAPI.Application.Games.Commands.UpdateGame;

public record UpdateGameCommand(Guid Id, string Title, string? Description, decimal Price) : IRequest<Unit>;
