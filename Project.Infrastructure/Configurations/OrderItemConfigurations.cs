using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Domain.Models.Orders;
using Project.Domain.Models.Products;

namespace Project.Infrastructure.Configurations;

public class OrderItemConfigurations : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder
            .Property(x => x.ProductName)
            .IsRequired()
            .HasMaxLength(ProductConstants.ProductNameMaxLengthValue);

        builder
            .Property(x => x.UnitPrice)
            .HasPrecision(18, 2);

        builder
            .Property(x => x.TotalPrice)
            .HasPrecision(18, 2);

        builder
            .Property(x => x.CreatedAt)
            .HasDefaultValueSql("getdate()");

        builder
            .Property(x => x.UpdatedAt)
            .HasDefaultValueSql("getdate()");

        builder.HasOne(i => i.Product)
            .WithMany()
            .HasForeignKey(i => i.ProductId);

        builder.HasOne(i => i.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(i => i.OrderId);
    }
}
