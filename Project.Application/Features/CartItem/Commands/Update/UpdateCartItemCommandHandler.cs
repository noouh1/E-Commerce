using Project.Application.Abstractions.Authentication;
using Project.Application.Abstractions.Messaging;
using Project.Application.Abstractions.Repositories;
using Project.Domain.Models.Products;
using Project.Domain.Responses;

namespace Project.Application.Features.CartItem.Commands.Update;

public class UpdateCartItemCommandHandler(
    IRepository<Domain.Models.CartItem.CartItem> itemRepository,
    IReadRepository<Domain.Models.Cart.Cart> cartRepository,
    IReadRepository<Product> productRepository,
    ICurrentUser currentUser)
    : ICommandHandler<UpdateCartItemCommand, Guid>
{
    public async Task<Response<Guid>> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
    {
        var item = await itemRepository.GetByIdAsync(request.ItemId, cancellationToken);
        if (item is null)
        {
            return Response<Guid>.NotFound("Cart item not found.");
        }

        var cart = await cartRepository.GetByIdAsync(item.CartId, cancellationToken);
        if (cart is null)
        {
            return Response<Guid>.NotFound("Cart not found.");
        }

        if (cart.UserId != currentUser.UserId)
        {
            return Response<Guid>.Forbidden("This cart belongs to another user.");
        }

        var product = await productRepository.GetByIdAsync(item.ProductId, cancellationToken);
        if (product is not null && request.Quantity > product.StockQuantity)
        {
            return Response<Guid>.Failure($"Only {product.StockQuantity} unit(s) of {product.Name} are in stock.");
        }

        item.Quantity = request.Quantity;
        item.TotalPrice = item.UnitPrice * item.Quantity;

        await itemRepository.UpdateAsync(item, cancellationToken);

        return Response<Guid>.Success(item.Id);
    }
}
