using Moq;
using Project.Application.Abstractions.Repositories;
using Project.Application.Features.CartItem.Commands.Update;
using Project.Domain.Models.Cart;
using Project.Domain.Models.Products;

namespace Project.Tests.Handlers;

public class UpdateCartItemCommandHandlerTests
{
    [Fact]
    public async Task Handle_RecomputesTheLineTotalWhenQuantityChanges()
    {
        var userId = Guid.NewGuid();
        var item = new Domain.Models.CartItem.CartItem
        {
            Id = Guid.NewGuid(),
            CartId = Guid.NewGuid(),
            ProductId = Guid.NewGuid(),
            Quantity = 1,
            UnitPrice = 25m,
            TotalPrice = 25m
        };

        var itemRepository = new Mock<IRepository<Domain.Models.CartItem.CartItem>>();
        itemRepository
            .Setup(r => r.GetByIdAsync(item.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(item);

        var cartRepository = new Mock<IReadRepository<Cart>>();
        cartRepository
            .Setup(r => r.GetByIdAsync(item.CartId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Cart { Id = item.CartId, UserId = userId });

        var productRepository = new Mock<IReadRepository<Product>>();
        productRepository
            .Setup(r => r.GetByIdAsync(item.ProductId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Product { Id = item.ProductId, Name = "Mouse", Price = 25m, StockQuantity = 10 });

        var handler = new UpdateCartItemCommandHandler(
            itemRepository.Object, cartRepository.Object, productRepository.Object, new TestCurrentUser(userId));

        var result = await handler.Handle(new UpdateCartItemCommand(item.Id, 4), CancellationToken.None);

        Assert.True(result.Status);
        Assert.Equal(4, item.Quantity);
        Assert.Equal(100m, item.TotalPrice);
        itemRepository.Verify(r => r.UpdateAsync(item, It.IsAny<CancellationToken>()), Times.Once);
    }
}
