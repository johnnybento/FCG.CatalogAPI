using FGC.CatalogAPI.Application.Library.DTOs;
using FGC.CatalogAPI.Domain.Repositories;
using MediatR;

namespace FGC.CatalogAPI.Application.Library.Queries.GetUserLibrary;

public class GetUserLibraryQueryHandler : IRequestHandler<GetUserLibraryQuery, IReadOnlyList<UserLibraryItemDto>>
{
    private readonly IUserGameLibraryRepository _library;

    public GetUserLibraryQueryHandler(IUserGameLibraryRepository library)
    {
        _library = library;
    }

    public async Task<IReadOnlyList<UserLibraryItemDto>> Handle(
        GetUserLibraryQuery request,
        CancellationToken cancellationToken)
    {
        var items = await _library.GetByUserIdAsync(request.UserId, cancellationToken);
        return items.Select(x => new UserLibraryItemDto(
            x.Id,
            x.GameId,
            x.Game!.Title,
            x.Game.Description,
            x.Game.Price,
            x.PurchasedAt)).ToList();
    }
}
