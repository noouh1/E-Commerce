using Ardalis.Specification;

namespace Project.Application.Features.CartItem.Specifications;

public class CartItemsSpec : Specification<Domain.Models.CartItem.CartItem>
{
    public CartItemsSpec(Guid cartId, int pageSize, int pageNumber)
    {
        Query
            .Where(i => i.CartId == cartId)
            .Include(i => i.Product)
            .OrderBy(i => i.CreatedAt)
            .Skip(pageSize * (pageNumber - 1))
            .Take(pageSize);
    }
}

public class CartItemsCountSpec : Specification<Domain.Models.CartItem.CartItem>
{
    public CartItemsCountSpec(Guid cartId)
    {
        Query.Where(i => i.CartId == cartId);
    }
}
