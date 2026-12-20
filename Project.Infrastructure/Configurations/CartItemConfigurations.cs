using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Project.Infrastructure.Configurations;

public class CartItemConfigurations : IEntityTypeConfiguration<Domain.Models.CartItem.CartItem>
{
    public void Configure(EntityTypeBuilder<Domain.Models.CartItem.CartItem> builder)
    {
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

        builder.HasOne(i => i.Cart)
            .WithMany(c => c.Items)
            .HasForeignKey(i => i.CartId);

        builder.HasIndex(i => new { i.CartId, i.ProductId }).IsUnique();
    }
}
