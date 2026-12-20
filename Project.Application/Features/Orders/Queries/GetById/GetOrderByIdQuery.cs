using Project.Application.Abstractions.Messaging;
using Project.Application.Features.Orders.Dtos;

namespace Project.Application.Features.Orders.Queries.GetById;

public record GetOrderByIdQuery(Guid id) : IQuery<OrderDto>;
