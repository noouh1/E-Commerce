using FluentValidation;
using Project.Domain.Models.Products;

namespace Project.Application.Features.Products.Commands.Update;

public class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductValidator()
    {
        RuleFor(p => p.Id)
            .NotEmpty().WithMessage("Product id is required.");

        RuleFor(p => p.Name)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(ProductConstants.ProductNameMaxLengthValue)
            .WithMessage(ProductConstants.ProductNameMaxLengthMessage);

        RuleFor(p => p.Description)
            .MaximumLength(ProductConstants.ProductDescriptionMaxLengthValue)
            .WithMessage(ProductConstants.ProductDescriptionMaxLengthMessage);

        RuleFor(p => p.ImageUrl)
            .MaximumLength(ProductConstants.ProductImageUrlMaxLengthValue)
            .WithMessage(ProductConstants.ProductImageUrlMaxLengthMessage);

        RuleFor(p => p.Price)
            .GreaterThan(0).WithMessage("Price must be greater than zero.");

        RuleFor(p => p.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("Stock quantity cannot be negative.");

        RuleFor(p => p.CategoryId)
            .NotEmpty().WithMessage("Category id is required.");
    }
}
