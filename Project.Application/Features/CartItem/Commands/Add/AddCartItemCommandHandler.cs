using Project.Application.Abstractions.Authentication;
using Project.Application.Abstractions.Messaging;
using Project.Application.Abstractions.Repositories;
using Project.Application.Features.Cart.Specifications;
using Project.Domain.Models.Products;
using Project.Domain.Responses;

namespace Project.Application.Features.CartItem.Commands.Add;

public class AddCartItemCommandHandler(
    IRepository<Domain.Models.CartItem.CartItem> itemRepository,
    IReadRepository<Domain.Models.Cart.Cart> cartRepository,
    IReadRepository<Product> productRepository,
    ICurrentUser currentUser)
    : ICommandHandler<AddCartItemCommand, Guid>
{
    public async Task<Response<Guid>> Handle(AddCartItemCommand request, CancellationToken cancellationToken)
    {
        var cart = await cartRepository.FirstOrDefaultAsync(new CartByIdSpec(request.CartId), cancellationToken);
        if (cart is null)
        {
            return Response<Guid>.NotFound("Cart not found.");
        }

        if (cart.UserId != currentUser.UserId)
        {
            return Response<Guid>.Forbidden("This cart belongs to another user.");
        }

        var product = await productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product is null)
        {
            return Response<Guid>.NotFound("Product not found.");
        }

        var existingItem = cart.Items?.FirstOrDefault(i => i.ProductId == request.ProductId);
        var requestedQuantity = request.Quantity + (existingItem?.Quantity ?? 0);

        if (requestedQuantity > product.StockQuantity)
        {
            return Response<Guid>.Failure($"Only {product.StockQuantity} unit(s) of {product.Name} are in stock.");
        }

        if (existingItem is not null)
        {
            existingItem.Quantity = requestedQuantity;
            existingItem.TotalPrice = existingItem.UnitPrice * existingItem.Quantity;

            await itemRepository.UpdateAsync(existingItem, cancellationToken);

            return Response<Guid>.Success(existingItem.Id);
        }

        var item = new Domain.Models.CartItem.CartItem
        {
            CartId = cart.Id,
            ProductId = product.Id,
            Quantity = request.Quantity,
            UnitPrice = product.Price,
            TotalPrice = product.Price * request.Quantity
        };

        await itemRepository.AddAsync(item, cancellationToken);

        return Response<Guid>.Created(item.Id);
    }
}
