using Ardalis.Specification;
using Project.Domain.Models.Products;

namespace Project.Application.Features.Products.Specifications;

public class ProductsSpec : Specification<Product>
{
    public ProductsSpec(string? name, Guid? categoryId, int pageSize, int pageNumber)
    {
        if (!string.IsNullOrWhiteSpace(name))
            Query.Where(x => x.Name.Contains(name));

        if (categoryId.HasValue)
            Query.Where(x => x.CategoryId == categoryId.Value);

        Query
            .OrderBy(x => x.Name)
            .Skip(pageSize * (pageNumber - 1))
            .Take(pageSize);
    }
}

/// <summary>
/// Same filters as <see cref="ProductsSpec"/> but without paging, so the total
/// record count is not limited to the current page.
/// </summary>
public class ProductsCountSpec : Specification<Product>
{
    public ProductsCountSpec(string? name, Guid? categoryId)
    {
        if (!string.IsNullOrWhiteSpace(name))
            Query.Where(x => x.Name.Contains(name));

        if (categoryId.HasValue)
            Query.Where(x => x.CategoryId == categoryId.Value);
    }
}
