using FluentValidation;

namespace Project.Application.Features.Orders.Commands.Place;

public class PlaceOrderCommandValidator : AbstractValidator<PlaceOrderCommand>
{
    public PlaceOrderCommandValidator()
    {
        RuleFor(c => c.CartId)
            .NotEmpty().WithMessage("Cart id is required.");
    }
}
