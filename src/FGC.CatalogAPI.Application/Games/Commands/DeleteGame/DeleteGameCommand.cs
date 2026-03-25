using MediatR;

namespace FGC.CatalogAPI.Application.Games.Commands.DeleteGame;

public record DeleteGameCommand(Guid Id) : IRequest<Unit>;
