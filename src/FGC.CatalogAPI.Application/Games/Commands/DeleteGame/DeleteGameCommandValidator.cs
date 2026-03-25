using FluentValidation;

namespace FGC.CatalogAPI.Application.Games.Commands.DeleteGame;

public class DeleteGameCommandValidator : AbstractValidator<DeleteGameCommand>
{
    public DeleteGameCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
