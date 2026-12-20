using Project.Application.Abstractions.Authentication;
using Project.Application.Abstractions.Data;
using Project.Application.Abstractions.Messaging;
using Project.Application.Abstractions.Repositories;
using Project.Application.Features.Cart.Specifications;
using Project.Application.Features.Orders.Dtos;
using Project.Domain.Models.Orders;
using Project.Domain.Models.Products;
using Project.Domain.Responses;

namespace Project.Application.Features.Orders.Commands.Place;

public class PlaceOrderCommandHandler(
    IRepository<Order> orderRepository,
    IRepository<Domain.Models.CartItem.CartItem> itemRepository,
    IReadRepository<Domain.Models.Cart.Cart> cartRepository,
    IReadRepository<Product> productRepository,
    IRepository<Product> productWriter,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser)
    : ICommandHandler<PlaceOrderCommand, OrderDto>
{
    public async Task<Response<OrderDto>> Handle(PlaceOrderCommand request, CancellationToken cancellationToken)
    {
        var cart = await cartRepository.FirstOrDefaultAsync(new CartByIdSpec(request.CartId), cancellationToken);
        if (cart is null)
        {
            return Response<OrderDto>.NotFound("Cart not found.");
        }

        if (cart.UserId != currentUser.UserId)
        {
            return Response<OrderDto>.Forbidden("This cart belongs to another user.");
        }

        var lines = cart.Items?.ToList() ?? new List<Domain.Models.CartItem.CartItem>();
        if (lines.Count == 0)
        {
            return Response<OrderDto>.Failure("The cart is empty, so there is nothing to order.");
        }

        return await unitOfWork.ExecuteInTransactionAsync(
            cancellation => PlaceAsync(cart, lines, cancellation),
            response => response.Status,
            cancellationToken);
    }

    private async Task<Response<OrderDto>> PlaceAsync(
        Domain.Models.Cart.Cart cart,
        List<Domain.Models.CartItem.CartItem> lines,
        CancellationToken cancellationToken)
    {
        var order = new Order
        {
            UserId = cart.UserId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var orderItems = new List<OrderItem>();

        foreach (var line in lines)
        {
            var product = await productRepository.GetByIdAsync(line.ProductId, cancellationToken);
            if (product is null)
            {
                return Response<OrderDto>.NotFound("Product not found.");
            }

            if (line.Quantity > product.StockQuantity)
            {
                return Response<OrderDto>.Failure($"Only {product.StockQuantity} unit(s) of {product.Name} are in stock.");
            }

            var unitPrice = line.UnitPrice;

            orderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = line.Quantity,
                UnitPrice = unitPrice,
                TotalPrice = unitPrice * line.Quantity,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });

            product.StockQuantity -= line.Quantity;
            product.UpdatedAt = DateTime.UtcNow;
            await productWriter.UpdateAsync(product, cancellationToken);
        }

        order.Items = orderItems;
        order.Total = orderItems.Sum(item => item.TotalPrice);

        await orderRepository.AddAsync(order, cancellationToken);

        foreach (var line in lines)
        {
            // A stub keeps the delete from dragging the cart line's product graph into the
            // change tracker, where the products this order just took stock from already live.
            await itemRepository.DeleteAsync(
                new Domain.Models.CartItem.CartItem { Id = line.Id },
                cancellationToken);
        }

        return Response<OrderDto>.Created(OrderDto.FromOrder(order));
    }
}
