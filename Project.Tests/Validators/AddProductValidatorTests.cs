using Moq;
using Project.Application.Abstractions.Repositories;
using Project.Application.Features.Products.Commands.Add;
using Project.Domain.Models.Categories;

namespace Project.Tests.Validators;

public class AddProductValidatorTests
{
    private static AddProductValidator CreateValidator(Guid existingCategoryId)
    {
        var categoryRepository = new Mock<IReadRepository<Category>>();
        categoryRepository
            .Setup(r => r.GetByIdAsync(existingCategoryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Category { Id = existingCategoryId, Name = "Electronics" });

        return new AddProductValidator(categoryRepository.Object);
    }

    [Fact]
    public async Task RejectsNonPositivePrices()
    {
        var categoryId = Guid.NewGuid();
        var validator = CreateValidator(categoryId);

        var result = await validator.ValidateAsync(
            new AddProductCommand("Mouse", null, null, 0m, 5, categoryId));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(AddProductCommand.Price));
    }

    [Fact]
    public async Task RejectsUnknownCategories()
    {
        var validator = CreateValidator(Guid.NewGuid());

        var result = await validator.ValidateAsync(
            new AddProductCommand("Mouse", null, null, 10m, 5, Guid.NewGuid()));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(AddProductCommand.CategoryId));
    }

    [Fact]
    public async Task AcceptsAValidProduct()
    {
        var categoryId = Guid.NewGuid();
        var validator = CreateValidator(categoryId);

        var result = await validator.ValidateAsync(
            new AddProductCommand("Mouse", "Wireless", "/images/products/mouse.jpg", 24.99m, 5, categoryId));

        Assert.True(result.IsValid);
    }
}
