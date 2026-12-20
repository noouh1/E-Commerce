using Project.Application.Abstractions.Messaging;
using Project.Application.Features.Orders.Dtos;
using Project.Domain.Filters;
using Project.Domain.Responses;

namespace Project.Application.Features.Orders.Queries.GetAll;

public record GetAllOrdersQuery() : BaseFilter, IQuery<PaginatedResult<OrderDto>>;
