using Project.Application.Abstractions.Authentication;
using Project.Application.Abstractions.Messaging;
using Project.Application.Abstractions.Repositories;
using Project.Application.Features.Cart.Dtos;
using Project.Application.Features.Cart.Specifications;
using Project.Domain.Responses;

namespace Project.Application.Features.Cart.Queries.GetAll;

public class GetAllCartQueryHandler(
    IReadRepository<Domain.Models.Cart.Cart> cartRepository,
    ICurrentUser currentUser)
    : IQueryHandler<GetAllCartQuery, PaginatedResult<CartDto>>
{
    public async Task<Response<PaginatedResult<CartDto>>> Handle(GetAllCartQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;
        if (userId is null)
        {
            return new Response<PaginatedResult<CartDto>>(null, "Authentication is required.", false, System.Net.HttpStatusCode.Unauthorized);
        }

        var carts = await cartRepository.ListAsync(
            new CartSpec(userId.Value, request.PageSize, request.PageNumber),
            cancellationToken);

        var totalRecords = await cartRepository.CountAsync(
            new CartsCountSpec(userId.Value),
            cancellationToken);

        var mappedCarts = carts.Select(CartDto.FromCart).ToList();

        return Response<CartDto>.GetData(mappedCarts, request.PageNumber, request.PageSize, totalRecords);
    }
}
