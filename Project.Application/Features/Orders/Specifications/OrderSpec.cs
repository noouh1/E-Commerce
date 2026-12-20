using Ardalis.Specification;
using Project.Domain.Models.Orders;

namespace Project.Application.Features.Orders.Specifications;

public class OrderSpec : Specification<Order>
{
    public OrderSpec(Guid userId, int pageSize, int pageNumber)
    {
        Query
            .Where(o => o.UserId == userId)
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .Skip(pageSize * (pageNumber - 1))
            .Take(pageSize);
    }
}

public class OrdersCountSpec : Specification<Order>
{
    public OrdersCountSpec(Guid userId)
    {
        Query.Where(o => o.UserId == userId);
    }
}

public class OrderByIdSpec : Specification<Order>
{
    public OrderByIdSpec(Guid id)
    {
        Query
            .Where(o => o.Id == id)
            .Include(o => o.Items);
    }
}
