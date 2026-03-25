using FGC.CatalogAPI.Application.Games.DTOs;
using MediatR;

namespace FGC.CatalogAPI.Application.Games.Queries.GetGameById;

public record GetGameByIdQuery(Guid Id) : IRequest<GameDto?>;
