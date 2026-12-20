using Project.Application.Abstractions.Authentication;
using Project.Application.Abstractions.Messaging;
using Project.Application.Abstractions.Repositories;
using Project.Application.Features.Orders.Dtos;
using Project.Application.Features.Orders.Specifications;
using Project.Domain.Models.Orders;
using Project.Domain.Responses;

namespace Project.Application.Features.Orders.Queries.GetAll;

public class GetAllOrdersQueryHandler(
    IReadRepository<Order> orderRepository,
    ICurrentUser currentUser)
    : IQueryHandler<GetAllOrdersQuery, PaginatedResult<OrderDto>>
{
    public async Task<Response<PaginatedResult<OrderDto>>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;
        if (userId is null)
        {
            return new Response<PaginatedResult<OrderDto>>(null, "Authentication is required.", false, System.Net.HttpStatusCode.Unauthorized);
        }

        var orders = await orderRepository.ListAsync(
            new OrderSpec(userId.Value, request.PageSize, request.PageNumber),
            cancellationToken);

        var totalRecords = await orderRepository.CountAsync(
            new OrdersCountSpec(userId.Value),
            cancellationToken);

        var mapped = orders.Select(OrderDto.FromOrder).ToList();

        return Response<OrderDto>.GetData(mapped, request.PageNumber, request.PageSize, totalRecords);
    }
}
