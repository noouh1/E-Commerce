using Project.Domain.Models.Orders;

namespace Project.Application.Features.Orders.Dtos;

public record OrderDto(
    Guid Id,
    Guid UserId,
    IReadOnlyList<OrderItemDto> Items,
    decimal Total,
    DateTime CreatedAt)
{
    public static OrderDto FromOrder(Order order)
    {
        var items = order.Items?
            .Select(item => new OrderItemDto(
                item.Id,
                item.ProductId,
                item.ProductName,
                item.Quantity,
                item.UnitPrice,
                item.TotalPrice))
            .ToList() ?? new List<OrderItemDto>();

        return new OrderDto(order.Id, order.UserId, items, order.Total, order.CreatedAt);
    }
}
