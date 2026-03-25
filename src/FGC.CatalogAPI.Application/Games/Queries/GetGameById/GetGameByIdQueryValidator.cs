using FluentValidation;

namespace FGC.CatalogAPI.Application.Games.Queries.GetGameById;

public class GetGameByIdQueryValidator : AbstractValidator<GetGameByIdQuery>
{
    public GetGameByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
