using FluentValidation;

namespace FGC.CatalogAPI.Application.Library.Queries.GetUserLibrary;

public class GetUserLibraryQueryValidator : AbstractValidator<GetUserLibraryQuery>
{
    public GetUserLibraryQueryValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}
