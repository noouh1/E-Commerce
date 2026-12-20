using Ardalis.Specification;
using Project.Domain.Models.Cart;

namespace Project.Application.Features.Cart.Specifications;

public class CartSpec : Specification<Domain.Models.Cart.Cart>
{
    public CartSpec(Guid userId, int pageSize, int pageNumber)
    {
        Query
            .Where(c => c.UserId == userId)
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .OrderByDescending(c => c.CreatedAt)
            .Skip(pageSize * (pageNumber - 1))
            .Take(pageSize);
    }
}

public class CartsCountSpec : Specification<Domain.Models.Cart.Cart>
{
    public CartsCountSpec(Guid userId)
    {
        Query.Where(c => c.UserId == userId);
    }
}

public class CartByIdSpec : Specification<Domain.Models.Cart.Cart>
{
    public CartByIdSpec(Guid id)
    {
        Query
            .Where(c => c.Id == id)
            .Include(c => c.Items)
            .ThenInclude(i => i.Product);
    }
}
