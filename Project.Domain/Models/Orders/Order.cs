using Project.Domain.Models.Base;

namespace Project.Domain.Models.Orders;

public class Order : Entity, IAuditableEntity, ISoftDeletableEntity
{
    public Guid UserId { get; set; }
    public decimal Total { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
