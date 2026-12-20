using Ardalis.Specification;
using Project.Domain.Models.Categories;

namespace Project.Application.Features.Categories.Specifications;

public class CategoriesSpec : Specification<Category>
{
    public CategoriesSpec(string? name, int pageSize, int pageNumber)
    {
        if (!string.IsNullOrWhiteSpace(name))
            Query.Where(x => x.Name.Contains(name));

        Query
            .OrderBy(x => x.Name)
            .Skip(pageSize * (pageNumber - 1))
            .Take(pageSize);
    }
}

/// <summary>
/// Same filters as <see cref="CategoriesSpec"/> but without paging, so the total
/// record count is not limited to the current page.
/// </summary>
public class CategoriesCountSpec : Specification<Category>
{
    public CategoriesCountSpec(string? name)
    {
        if (!string.IsNullOrWhiteSpace(name))
            Query.Where(x => x.Name.Contains(name));
    }
}
