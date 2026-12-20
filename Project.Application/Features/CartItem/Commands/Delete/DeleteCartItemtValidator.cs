using FluentValidation;

namespace Project.Application.Features.CartItem.Commands.Delete;

public class DeleteCartItemValidator : AbstractValidator<DeleteCartItemCommand>
{
    public DeleteCartItemValidator()
    {
        RuleFor(p => p.ItemId)
            .NotEmpty().WithMessage("Cart item id is required.");
    }
}
