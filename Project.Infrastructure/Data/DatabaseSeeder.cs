using Microsoft.EntityFrameworkCore;
using Project.Domain.Models.Categories;
using Project.Domain.Models.Products;

namespace Project.Infrastructure.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Set<Category>().AnyAsync(cancellationToken))
        {
            return;
        }

        var electronics = new Category { Id = Guid.NewGuid(), Name = "Electronics" };
        var books = new Category { Id = Guid.NewGuid(), Name = "Books" };
        var home = new Category { Id = Guid.NewGuid(), Name = "Home" };

        var products = new[]
        {
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Wireless Mouse",
                Description = "Rechargeable 2.4 GHz mouse with a silent click.",
                Price = 24.99m,
                StockQuantity = 40,
                CategoryId = electronics.Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "USB-C Hub",
                Description = "Seven-port hub: HDMI, USB 3.0, SD card reader and 100 W pass-through charging.",
                Price = 39.50m,
                StockQuantity = 25,
                CategoryId = electronics.Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Mechanical Keyboard",
                Description = "Tenkeyless keyboard with brown switches and a detachable cable.",
                Price = 79.00m,
                StockQuantity = 15,
                CategoryId = electronics.Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Clean Code",
                Description = "A handbook of agile software craftsmanship.",
                Price = 32.00m,
                StockQuantity = 10,
                CategoryId = books.Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Desk Lamp",
                Description = "LED lamp with three colour temperatures and adjustable brightness.",
                Price = 18.75m,
                StockQuantity = 30,
                CategoryId = home.Id
            }
        };

        context.AddRange(electronics, books, home);
        context.AddRange(products);

        await context.SaveChangesAsync(cancellationToken);
    }
}
