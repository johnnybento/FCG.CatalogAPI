using MediatR;

namespace FGC.CatalogAPI.Application.Games.Commands.CreateGame;

public record CreateGameCommand(string Title, string? Description, decimal Price) : IRequest<GameCreatedDto>;

public record GameCreatedDto(Guid Id, string Title, string Description, decimal Price);
