using Project.Application.Abstractions.Authentication;
using Project.Application.Abstractions.Messaging;
using Project.Application.Abstractions.Repositories;
using Project.Application.Features.Cart.Dtos;
using Project.Application.Features.Cart.Specifications;
using Project.Domain.Responses;

namespace Project.Application.Features.Cart.Queries.GetById;

public class GetCartByIdQueryHandler(
    IReadRepository<Domain.Models.Cart.Cart> cartRepository,
    ICurrentUser currentUser)
    : IQueryHandler<GetCartByIdQuery, CartDto>
{
    public async Task<Response<CartDto>> Handle(GetCartByIdQuery request, CancellationToken cancellationToken)
    {
        var cart = await cartRepository.FirstOrDefaultAsync(new CartByIdSpec(request.id), cancellationToken);
        if (cart is null)
        {
            return Response<CartDto>.NotFound("Cart not found.");
        }

        if (cart.UserId != currentUser.UserId)
        {
            return Response<CartDto>.Forbidden("This cart belongs to another user.");
        }

        return Response<CartDto>.Success(CartDto.FromCart(cart));
    }
}
