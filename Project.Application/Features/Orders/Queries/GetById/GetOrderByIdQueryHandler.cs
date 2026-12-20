using Project.Application.Abstractions.Authentication;
using Project.Application.Abstractions.Messaging;
using Project.Application.Abstractions.Repositories;
using Project.Application.Features.Orders.Dtos;
using Project.Application.Features.Orders.Specifications;
using Project.Domain.Models.Orders;
using Project.Domain.Responses;

namespace Project.Application.Features.Orders.Queries.GetById;

public class GetOrderByIdQueryHandler(
    IReadRepository<Order> orderRepository,
    ICurrentUser currentUser)
    : IQueryHandler<GetOrderByIdQuery, OrderDto>
{
    public async Task<Response<OrderDto>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await orderRepository.FirstOrDefaultAsync(new OrderByIdSpec(request.id), cancellationToken);
        if (order is null)
        {
            return Response<OrderDto>.NotFound("Order not found.");
        }

        if (order.UserId != currentUser.UserId)
        {
            return Response<OrderDto>.Forbidden("This order belongs to another user.");
        }

        return Response<OrderDto>.Success(OrderDto.FromOrder(order));
    }
}
