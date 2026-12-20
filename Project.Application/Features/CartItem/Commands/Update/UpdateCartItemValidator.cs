using FluentValidation;

namespace Project.Application.Features.CartItem.Commands.Update;

public class UpdateCartItemValidator : AbstractValidator<UpdateCartItemCommand>
{
    public UpdateCartItemValidator()
    {
        RuleFor(p => p.ItemId)
            .NotEmpty().WithMessage("Item id is required.");

        RuleFor(p => p.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be at least 1.")
            .LessThanOrEqualTo(100).WithMessage("Quantity cannot exceed 100 per line.");
    }
}
