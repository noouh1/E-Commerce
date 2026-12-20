using Moq;
using Project.Application.Abstractions.Repositories;
using Project.Application.Features.CartItem.Commands.Add;
using Project.Domain.Models.Cart;
using Project.Domain.Models.Products;

namespace Project.Tests.Handlers;

public class AddCartItemCommandHandlerTests
{
    private readonly Mock<IRepository<Domain.Models.CartItem.CartItem>> _itemRepository = new();
    private readonly Mock<IReadRepository<Cart>> _cartRepository = new();
    private readonly Mock<IReadRepository<Product>> _productRepository = new();

    private AddCartItemCommandHandler CreateHandler(Guid userId) =>
        new(_itemRepository.Object, _cartRepository.Object, _productRepository.Object, new TestCurrentUser(userId));

    private static Cart CartFor(Guid userId, params Domain.Models.CartItem.CartItem[] items) =>
        new() { Id = Guid.NewGuid(), UserId = userId, Items = items.ToList() };

    private static Product ProductAt(decimal price, int stock) =>
        new() { Id = Guid.NewGuid(), Name = "Keyboard", Price = price, StockQuantity = stock };

    private void SetupCart(Cart cart) =>
        _cartRepository
            .Setup(r => r.FirstOrDefaultAsync(It.IsAny<Ardalis.Specification.ISpecification<Cart>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);

    private void SetupProduct(Product product) =>
        _productRepository
            .Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

    [Fact]
    public async Task Handle_UsesTheProductPrice_NotAClientSuppliedPrice()
    {
        var userId = Guid.NewGuid();
        var cart = CartFor(userId);
        var product = ProductAt(79.00m, 10);
        SetupCart(cart);
        SetupProduct(product);

        var result = await CreateHandler(userId).Handle(
            new AddCartItemCommand(cart.Id, product.Id, 2), CancellationToken.None);

        Assert.Equal(System.Net.HttpStatusCode.Created, result.StatusCode);
        _itemRepository.Verify(r => r.AddAsync(
            It.Is<Domain.Models.CartItem.CartItem>(i =>
                i.ProductId == product.Id &&
                i.Quantity == 2 &&
                i.UnitPrice == 79.00m &&
                i.TotalPrice == 158.00m),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_RejectsQuantitiesAboveStock()
    {
        var userId = Guid.NewGuid();
        var cart = CartFor(userId);
        var product = ProductAt(10m, 3);
        SetupCart(cart);
        SetupProduct(product);

        var result = await CreateHandler(userId).Handle(
            new AddCartItemCommand(cart.Id, product.Id, 4), CancellationToken.None);

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, result.StatusCode);
        Assert.False(result.Status);
        _itemRepository.Verify(r => r.AddAsync(It.IsAny<Domain.Models.CartItem.CartItem>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_RefusesToTouchAnotherUsersCart()
    {
        var cart = CartFor(Guid.NewGuid());
        var product = ProductAt(10m, 5);
        SetupCart(cart);
        SetupProduct(product);

        var result = await CreateHandler(Guid.NewGuid()).Handle(
            new AddCartItemCommand(cart.Id, product.Id, 1), CancellationToken.None);

        Assert.Equal(System.Net.HttpStatusCode.Forbidden, result.StatusCode);
        _itemRepository.Verify(r => r.AddAsync(It.IsAny<Domain.Models.CartItem.CartItem>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_AddsToAnExistingLineInsteadOfCreatingADuplicate()
    {
        var userId = Guid.NewGuid();
        var product = ProductAt(20m, 10);
        var cart = CartFor(userId);
        var existing = new Domain.Models.CartItem.CartItem
        {
            Id = Guid.NewGuid(),
            CartId = cart.Id,
            ProductId = product.Id,
            Quantity = 1,
            UnitPrice = 20m,
            TotalPrice = 20m
        };
        cart.Items = new List<Domain.Models.CartItem.CartItem> { existing };
        SetupCart(cart);
        SetupProduct(product);

        var result = await CreateHandler(userId).Handle(
            new AddCartItemCommand(cart.Id, product.Id, 2), CancellationToken.None);

        Assert.True(result.Status);
        Assert.Equal(3, existing.Quantity);
        Assert.Equal(60m, existing.TotalPrice);
        _itemRepository.Verify(r => r.UpdateAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
        _itemRepository.Verify(r => r.AddAsync(It.IsAny<Domain.Models.CartItem.CartItem>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
