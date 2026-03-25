using FGC.CatalogAPI.Application.Library.DTOs;
using MediatR;

namespace FGC.CatalogAPI.Application.Library.Queries.GetUserLibrary;

public record GetUserLibraryQuery(Guid UserId) : IRequest<IReadOnlyList<UserLibraryItemDto>>;
