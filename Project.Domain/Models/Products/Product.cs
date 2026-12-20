using Project.Domain.Models.Base;
using Project.Domain.Models.Categories;

namespace Project.Domain.Models.Products
{
    public class Product : Entity, IAuditableEntity, ISoftDeletableEntity
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        /// <summary>A path or absolute URL to the product photo. Optional: not every lot has one.</summary>
        public string? ImageUrl { get; set; }

        public Guid CategoryId { get; set; }
        public virtual Category Category { get; set; } = null!;
    }
}
