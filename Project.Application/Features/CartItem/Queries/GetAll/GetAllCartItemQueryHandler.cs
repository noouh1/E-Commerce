using AutoMapper;
using Project.Application.Abstractions.Authentication;
using Project.Application.Abstractions.Messaging;
using Project.Application.Abstractions.Repositories;
using Project.Application.Features.CartItem.Dtos;
using Project.Application.Features.CartItem.Specifications;
using Project.Domain.Responses;

namespace Project.Application.Features.CartItem.Queries.GetAll;

public class GetAllCartItemQueryHandler(
    IMapper mapper,
    IReadRepository<Domain.Models.CartItem.CartItem> itemRepository,
    IReadRepository<Domain.Models.Cart.Cart> cartRepository,
    ICurrentUser currentUser)
    : IQueryHandler<GetAllCartItemQuery, PaginatedResult<CartItemDto>>
{
    public async Task<Response<PaginatedResult<CartItemDto>>> Handle(GetAllCartItemQuery request, CancellationToken cancellationToken)
    {
        var cart = await cartRepository.GetByIdAsync(request.CartId, cancellationToken);
        if (cart is null)
        {
            return new Response<PaginatedResult<CartItemDto>>(null, "Cart not found.", false, System.Net.HttpStatusCode.NotFound);
        }

        if (cart.UserId != currentUser.UserId)
        {
            return new Response<PaginatedResult<CartItemDto>>(null, "This cart belongs to another user.", false, System.Net.HttpStatusCode.Forbidden);
        }

        var items = await itemRepository.ListAsync(
            new CartItemsSpec(request.CartId, request.PageSize, request.PageNumber),
            cancellationToken);

        var totalRecords = await itemRepository.CountAsync(
            new CartItemsCountSpec(request.CartId),
            cancellationToken);

        var mappedItems = mapper.Map<IEnumerable<CartItemDto>>(items);

        return Response<CartItemDto>.GetData(mappedItems, request.PageNumber, request.PageSize, totalRecords);
    }
}
