using Microsoft.EntityFrameworkCore;
using Project.Domain.Models.Categories;
using Project.Domain.Models.Products;

namespace Project.Infrastructure.Data;

/// <summary>
/// The demo catalogue: four categories and thirty-two lots, each with a photo. It only runs when the
/// database has no categories, so it never duplicates rows or overwrites a real catalogue.
/// </summary>
public static class DatabaseSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Set<Category>().AnyAsync(cancellationToken))
        {
            return;
        }

        var categories = new Dictionary<string, Category>();

        categories["Desk"] = new Category { Id = Guid.NewGuid(), Name = "Desk" };
        categories["Home"] = new Category { Id = Guid.NewGuid(), Name = "Home" };
        categories["Books"] = new Category { Id = Guid.NewGuid(), Name = "Books" };
        categories["Electronics"] = new Category { Id = Guid.NewGuid(), Name = "Electronics" };

        var products = new List<Product>
        {
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Desk Lamp",
                Description = "LED lamp with three colour temperatures and adjustable brightness.",
                Price = 18.75m,
                StockQuantity = 30,
                ImageUrl = "/images/products/desk-lamp.jpg",
                CategoryId = categories["Desk"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Mechanical Keyboard",
                Description = "Tenkeyless keyboard with brown switches and a detachable cable.",
                Price = 79.0m,
                StockQuantity = 15,
                ImageUrl = "/images/products/mechanical-keyboard.jpg",
                CategoryId = categories["Desk"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Wireless Mouse",
                Description = "Rechargeable 2.4 GHz mouse with a silent click.",
                Price = 24.99m,
                StockQuantity = 40,
                ImageUrl = "/images/products/wireless-mouse.jpg",
                CategoryId = categories["Desk"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "USB-C Hub",
                Description = "Seven-port hub: HDMI, USB 3.0, SD card reader and 100 W pass-through charging.",
                Price = 39.5m,
                StockQuantity = 25,
                ImageUrl = "/images/products/usb-c-hub.jpg",
                CategoryId = categories["Desk"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Laptop Stand",
                Description = "Folded aluminium stand that lifts the screen to eye level.",
                Price = 34.0m,
                StockQuantity = 18,
                ImageUrl = "/images/products/laptop-stand.jpg",
                CategoryId = categories["Desk"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Desk Mat",
                Description = "Wool felt mat, 80 by 40 cm, stitched edge, warm grey.",
                Price = 29.0m,
                StockQuantity = 22,
                ImageUrl = "/images/products/desk-mat.jpg",
                CategoryId = categories["Desk"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Monitor Riser",
                Description = "Solid oak riser with a shelf for the keyboard underneath.",
                Price = 45.0m,
                StockQuantity = 12,
                ImageUrl = "/images/products/monitor-riser.jpg",
                CategoryId = categories["Desk"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Cable Tray",
                Description = "Powder-coated steel tray that clamps under the desk.",
                Price = 22.0m,
                StockQuantity = 26,
                ImageUrl = "/images/products/cable-tray.jpg",
                CategoryId = categories["Desk"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Ceramic Mug",
                Description = "Stoneware mug, 300 ml, matte glaze outside and clear inside.",
                Price = 12.5m,
                StockQuantity = 60,
                ImageUrl = "/images/products/ceramic-mug.jpg",
                CategoryId = categories["Home"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Pour-Over Kettle",
                Description = "Gooseneck kettle, 1 litre, brushed steel with a wooden handle.",
                Price = 54.0m,
                StockQuantity = 14,
                ImageUrl = "/images/products/pour-over-kettle.jpg",
                CategoryId = categories["Home"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Cotton Throw",
                Description = "Woven cotton throw, 130 by 170 cm, natural undyed yarn.",
                Price = 38.0m,
                StockQuantity = 20,
                ImageUrl = "/images/products/cotton-throw.jpg",
                CategoryId = categories["Home"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Stoneware Bowl",
                Description = "Serving bowl, 24 cm, reactive glaze, dishwasher safe.",
                Price = 16.0m,
                StockQuantity = 35,
                ImageUrl = "/images/products/stoneware-bowl.jpg",
                CategoryId = categories["Home"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Linen Cushion",
                Description = "Washed linen cover, 45 by 45 cm, with a feather insert.",
                Price = 26.0m,
                StockQuantity = 28,
                ImageUrl = "/images/products/linen-cushion.jpg",
                CategoryId = categories["Home"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Walnut Coasters",
                Description = "Set of four solid walnut coasters with a cork base.",
                Price = 18.0m,
                StockQuantity = 45,
                ImageUrl = "/images/products/walnut-coasters.jpg",
                CategoryId = categories["Home"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Glass Carafe",
                Description = "Borosilicate carafe, 1 litre, with a cork stopper.",
                Price = 21.0m,
                StockQuantity = 24,
                ImageUrl = "/images/products/glass-carafe.jpg",
                CategoryId = categories["Home"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Wall Clock",
                Description = "Silent sweep clock, 30 cm, oak rim and printed face.",
                Price = 42.0m,
                StockQuantity = 16,
                ImageUrl = "/images/products/wall-clock.jpg",
                CategoryId = categories["Home"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Clean Code",
                Description = "A handbook of agile software craftsmanship.",
                Price = 32.0m,
                StockQuantity = 10,
                ImageUrl = "/images/products/clean-code.jpg",
                CategoryId = categories["Books"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "The Pragmatic Programmer",
                Description = "Your journey to mastery, twentieth anniversary edition.",
                Price = 34.0m,
                StockQuantity = 12,
                ImageUrl = "/images/products/pragmatic-programmer.jpg",
                CategoryId = categories["Books"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Designing Data-Intensive Applications",
                Description = "The big ideas behind reliable, scalable and maintainable systems.",
                Price = 44.0m,
                StockQuantity = 9,
                ImageUrl = "/images/products/designing-data-intensive-applications.jpg",
                CategoryId = categories["Books"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Refactoring",
                Description = "Improving the design of existing code, second edition.",
                Price = 39.0m,
                StockQuantity = 11,
                ImageUrl = "/images/products/refactoring.jpg",
                CategoryId = categories["Books"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Domain-Driven Design",
                Description = "Tackling complexity in the heart of software.",
                Price = 46.0m,
                StockQuantity = 7,
                ImageUrl = "/images/products/domain-driven-design.jpg",
                CategoryId = categories["Books"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "The Mythical Man-Month",
                Description = "Essays on software engineering, anniversary edition.",
                Price = 28.0m,
                StockQuantity = 14,
                ImageUrl = "/images/products/mythical-man-month.jpg",
                CategoryId = categories["Books"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Working Effectively with Legacy Code",
                Description = "Techniques for getting a test harness around old code.",
                Price = 37.0m,
                StockQuantity = 8,
                ImageUrl = "/images/products/legacy-code.jpg",
                CategoryId = categories["Books"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Code Complete",
                Description = "A practical handbook of software construction.",
                Price = 41.0m,
                StockQuantity = 10,
                ImageUrl = "/images/products/code-complete.jpg",
                CategoryId = categories["Books"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Wireless Earbuds",
                Description = "True wireless earbuds with a charging case and 24 hours of playback.",
                Price = 89.0m,
                StockQuantity = 20,
                ImageUrl = "/images/products/wireless-earbuds.jpg",
                CategoryId = categories["Electronics"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Bluetooth Speaker",
                Description = "Portable speaker, 12 hours of battery, splash resistant.",
                Price = 65.0m,
                StockQuantity = 17,
                ImageUrl = "/images/products/bluetooth-speaker.jpg",
                CategoryId = categories["Electronics"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Power Bank",
                Description = "20,000 mAh battery with 30 W USB-C output.",
                Price = 36.0m,
                StockQuantity = 33,
                ImageUrl = "/images/products/power-bank.jpg",
                CategoryId = categories["Electronics"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Noise-Cancelling Headphones",
                Description = "Over-ear headphones with active noise cancelling and 30 hours of battery.",
                Price = 129.0m,
                StockQuantity = 9,
                ImageUrl = "/images/products/headphones.jpg",
                CategoryId = categories["Electronics"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "USB-C Charger",
                Description = "65 W gallium nitride charger with two ports.",
                Price = 29.0m,
                StockQuantity = 41,
                ImageUrl = "/images/products/usb-c-charger.jpg",
                CategoryId = categories["Electronics"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Smart Plug",
                Description = "Wi-Fi plug with energy monitoring and a physical switch.",
                Price = 15.0m,
                StockQuantity = 55,
                ImageUrl = "/images/products/smart-plug.jpg",
                CategoryId = categories["Electronics"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Portable SSD",
                Description = "1 TB solid state drive, USB 3.2, pocket sized.",
                Price = 98.0m,
                StockQuantity = 13,
                ImageUrl = "/images/products/portable-ssd.jpg",
                CategoryId = categories["Electronics"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Webcam",
                Description = "1080p webcam with a privacy shutter and a dual microphone.",
                Price = 49.0m,
                StockQuantity = 19,
                ImageUrl = "/images/products/webcam.jpg",
                CategoryId = categories["Electronics"].Id
            },
        };

        context.AddRange(categories.Values);
        context.AddRange(products);

        await context.SaveChangesAsync(cancellationToken);
    }
}
