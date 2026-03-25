using FluentValidation;

namespace FGC.CatalogAPI.Application.Games.Commands.PurchaseGame;

public class PurchaseGameCommandValidator : AbstractValidator<PurchaseGameCommand>
{
    public PurchaseGameCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.GameId)
            .NotEmpty();
    }
}
