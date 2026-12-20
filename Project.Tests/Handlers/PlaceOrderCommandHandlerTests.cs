using System.Net;
using Moq;
using Project.Application.Abstractions.Data;
using Project.Application.Abstractions.Repositories;
using Project.Application.Features.Orders.Commands.Place;
using Project.Application.Features.Orders.Dtos;
using Project.Domain.Models.Cart;
using Project.Domain.Models.Orders;
using Project.Domain.Models.Products;
using Project.Domain.Responses;

namespace Project.Tests.Handlers;

public class PlaceOrderCommandHandlerTests
{
    private readonly Mock<IRepository<Order>> _orderRepository = new();
    private readonly Mock<IRepository<Domain.Models.CartItem.CartItem>> _itemRepository = new();
    private readonly Mock<IReadRepository<Cart>> _cartRepository = new();
    private readonly Mock<IReadRepository<Product>> _productRepository = new();
    private readonly Mock<IRepository<Product>> _productWriter = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private Func<Response<OrderDto>, bool>? _commitDecision;

    public PlaceOrderCommandHandlerTests()
    {
        _unitOfWork
            .Setup(u => u.ExecuteInTransactionAsync(
                It.IsAny<Func<CancellationToken, Task<Response<OrderDto>>>>(),
                It.IsAny<Func<Response<OrderDto>, bool>>(),
                It.IsAny<CancellationToken>()))
            .Returns((
                Func<CancellationToken, Task<Response<OrderDto>>> operation,
                Func<Response<OrderDto>, bool> commit,
                CancellationToken cancellationToken) =>
            {
                _commitDecision = commit;
                return operation(cancellationToken);
            });
    }

    private PlaceOrderCommandHandler CreateHandler(Guid userId) =>
        new(
            _orderRepository.Object,
            _itemRepository.Object,
            _cartRepository.Object,
            _productRepository.Object,
            _productWriter.Object,
            _unitOfWork.Object,
            new TestCurrentUser(userId));

    private static Cart CartFor(Guid userId, params Domain.Models.CartItem.CartItem[] items)
    {
        var cart = new Cart { Id = Guid.NewGuid(), UserId = userId };
        foreach (var item in items)
        {
            item.CartId = cart.Id;
        }

        cart.Items = items.ToList();
        return cart;
    }

    private static Product ProductAt(decimal price, int stock, string name = "Keyboard") =>
        new() { Id = Guid.NewGuid(), Name = name, Price = price, StockQuantity = stock };

    private static Domain.Models.CartItem.CartItem LineFor(Product product, int quantity) =>
        new()
        {
            Id = Guid.NewGuid(),
            ProductId = product.Id,
            Quantity = quantity,
            UnitPrice = product.Price,
            TotalPrice = product.Price * quantity
        };

    private void SetupCart(Cart cart) =>
        _cartRepository
            .Setup(r => r.FirstOrDefaultAsync(It.IsAny<Ardalis.Specification.ISpecification<Cart>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);

    private void SetupProduct(Product product) =>
        _productRepository
            .Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

    [Fact]
    public async Task Handle_BuildsTheOrderFromTheCartLines_AtThePriceTheServerHolds()
    {
        var userId = Guid.NewGuid();
        var keyboard = ProductAt(79.00m, 10, "Keyboard");
        var lamp = ProductAt(42.00m, 4, "Lamp");
        var cart = CartFor(userId, LineFor(keyboard, 2), LineFor(lamp, 1));
        SetupCart(cart);
        SetupProduct(keyboard);
        SetupProduct(lamp);

        var result = await CreateHandler(userId).Handle(new PlaceOrderCommand(cart.Id), CancellationToken.None);

        Assert.Equal(HttpStatusCode.Created, result.StatusCode);
        Assert.True(result.Status);
        Assert.Equal(200.00m, result.Data!.Total);
        Assert.Equal(2, result.Data.Items.Count);
        _orderRepository.Verify(r => r.AddAsync(
            It.Is<Order>(o =>
                o.UserId == userId &&
                o.Total == 200.00m &&
                o.Items.Count == 2),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_TakesTheStockDown_ForEveryLine()
    {
        var userId = Guid.NewGuid();
        var keyboard = ProductAt(79.00m, 10, "Keyboard");
        var cart = CartFor(userId, LineFor(keyboard, 3));
        SetupCart(cart);
        SetupProduct(keyboard);

        await CreateHandler(userId).Handle(new PlaceOrderCommand(cart.Id), CancellationToken.None);

        Assert.Equal(7, keyboard.StockQuantity);
        _productWriter.Verify(r => r.UpdateAsync(
            It.Is<Product>(p => p.Id == keyboard.Id && p.StockQuantity == 7),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ClearsTheCart_OnceTheOrderIsPlaced()
    {
        var userId = Guid.NewGuid();
        var keyboard = ProductAt(79.00m, 10, "Keyboard");
        var line = LineFor(keyboard, 1);
        var cart = CartFor(userId, line);
        SetupCart(cart);
        SetupProduct(keyboard);

        await CreateHandler(userId).Handle(new PlaceOrderCommand(cart.Id), CancellationToken.None);

        _itemRepository.Verify(r => r.DeleteAsync(
            It.Is<Domain.Models.CartItem.CartItem>(i => i.Id == line.Id),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_RejectsAQuantityAboveStock_AndLeavesTheCartAlone()
    {
        var userId = Guid.NewGuid();
        var keyboard = ProductAt(79.00m, 2, "Keyboard");
        var cart = CartFor(userId, LineFor(keyboard, 5));
        SetupCart(cart);
        SetupProduct(keyboard);

        var result = await CreateHandler(userId).Handle(new PlaceOrderCommand(cart.Id), CancellationToken.None);

        Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
        Assert.False(result.Status);
        _orderRepository.Verify(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
        _itemRepository.Verify(r => r.DeleteAsync(It.IsAny<Domain.Models.CartItem.CartItem>(), It.IsAny<CancellationToken>()), Times.Never);
        Assert.False(_commitDecision!(result));
    }

    [Fact]
    public async Task Handle_RejectsAnEmptyCart()
    {
        var userId = Guid.NewGuid();
        var cart = CartFor(userId);
        SetupCart(cart);

        var result = await CreateHandler(userId).Handle(new PlaceOrderCommand(cart.Id), CancellationToken.None);

        Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
        _orderRepository.Verify(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_RefusesToOrderAnotherUsersCart()
    {
        var cart = CartFor(Guid.NewGuid(), LineFor(ProductAt(10m, 5), 1));
        SetupCart(cart);

        var result = await CreateHandler(Guid.NewGuid()).Handle(new PlaceOrderCommand(cart.Id), CancellationToken.None);

        Assert.Equal(HttpStatusCode.Forbidden, result.StatusCode);
        _orderRepository.Verify(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ReturnsNotFound_WhenTheCartIsGone()
    {
        var userId = Guid.NewGuid();
        _cartRepository
            .Setup(r => r.FirstOrDefaultAsync(It.IsAny<Ardalis.Specification.ISpecification<Cart>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Cart?)null);

        var result = await CreateHandler(userId).Handle(new PlaceOrderCommand(Guid.NewGuid()), CancellationToken.None);

        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
    }
}
