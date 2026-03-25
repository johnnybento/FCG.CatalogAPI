using FGC.CatalogAPI.Application.Games.DTOs;
using MediatR;

namespace FGC.CatalogAPI.Application.Games.Queries.GetAllGames;

public record GetAllGamesQuery : IRequest<IReadOnlyList<GameDto>>;
