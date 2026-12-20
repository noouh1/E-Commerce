using Project.Application.Abstractions.Authentication;
using Project.Application.Abstractions.Messaging;
using Project.Application.Abstractions.Repositories;
using Project.Domain.Responses;

namespace Project.Application.Features.Cart.Commands.Delete;

public class DeleteCartCommandHandler(
    IRepository<Domain.Models.Cart.Cart> cartRepository,
    ICurrentUser currentUser)
    : ICommandHandler<DeleteCartCommand, Guid>
{
    public async Task<Response<Guid>> Handle(DeleteCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await cartRepository.GetByIdAsync(request.id, cancellationToken);
        if (cart is null)
        {
            return Response<Guid>.NotFound("Cart not found.");
        }

        if (cart.UserId != currentUser.UserId)
        {
            return Response<Guid>.Forbidden("This cart belongs to another user.");
        }

        await cartRepository.DeleteAsync(cart, cancellationToken);

        return Response<Guid>.Success(request.id);
    }
}
