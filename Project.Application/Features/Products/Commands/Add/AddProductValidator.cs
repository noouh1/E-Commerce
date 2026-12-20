using FluentValidation;
using Project.Application.Abstractions.Repositories;
using Project.Domain.Models.Categories;
using Project.Domain.Models.Products;

namespace Project.Application.Features.Products.Commands.Add;

public class AddProductValidator : AbstractValidator<AddProductCommand>
{
    private readonly IReadRepository<Category> _categoryRepository;

    public AddProductValidator(IReadRepository<Category> categoryRepository)
    {
        _categoryRepository = categoryRepository;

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
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Category id is required.")
            .MustAsync(async (categoryId, cancellationToken) =>
                await _categoryRepository.GetByIdAsync(categoryId, cancellationToken) is not null)
            .WithMessage("Category does not exist.");
    }
}
