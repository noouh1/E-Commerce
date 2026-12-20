using Project.Application.Abstractions.Authentication;
using Project.Application.Abstractions.Messaging;
using Project.Application.Abstractions.Repositories;
using Project.Domain.Responses;

namespace Project.Application.Features.CartItem.Commands.Delete;

public class DeleteCartItemCommandHandler(
    IRepository<Domain.Models.CartItem.CartItem> itemRepository,
    IReadRepository<Domain.Models.Cart.Cart> cartRepository,
    ICurrentUser currentUser)
    : ICommandHandler<DeleteCartItemCommand, Guid>
{
    public async Task<Response<Guid>> Handle(DeleteCartItemCommand request, CancellationToken cancellationToken)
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

        await itemRepository.DeleteAsync(item, cancellationToken);

        return Response<Guid>.Success(request.ItemId);
    }
}
