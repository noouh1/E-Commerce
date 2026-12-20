using Project.Application.Features.CartItem.Dtos;

namespace Project.Application.Features.Cart.Dtos;

public record CartDto(
    Guid Id,
    Guid UserId,
    IReadOnlyList<CartItemDto> Items,
    decimal Total)
{
    public static CartDto FromCart(Domain.Models.Cart.Cart cart)
    {
        var items = cart.Items?
            .Select(item => new CartItemDto(
                item.Id,
                item.ProductId,
                item.Product?.Name ?? string.Empty,
                item.Quantity,
                item.UnitPrice,
                item.TotalPrice))
            .ToList() ?? new List<CartItemDto>();

        return new CartDto(cart.Id, cart.UserId, items, items.Sum(item => item.TotalPrice));
    }
}
