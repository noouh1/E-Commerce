using Microsoft.EntityFrameworkCore;
using Project.Domain.Models.Categories;
using Project.Domain.Models.Products;

namespace Project.Infrastructure.Data;

/// <summary>
/// The demo catalogue: four categories and thirty-five lots, each with a photo. It adds what is
/// missing and never duplicates a lot, so it is safe to run against a database that is already live.
/// </summary>
public static class DatabaseSeeder
{
    private static readonly string[] CategoryNames = { "Desk", "Home", "Books", "Electronics" };

    public static async Task SeedAsync(ApplicationDbContext context, CancellationToken cancellationToken = default)
    {
        var categories = await context.Set<Category>().ToDictionaryAsync(category => category.Name, cancellationToken);

        foreach (var name in CategoryNames)
        {
            if (categories.ContainsKey(name))
            {
                continue;
            }

            var category = new Category { Id = Guid.NewGuid(), Name = name };
            categories[name] = category;
            context.Add(category);
        }

        // Categories first: every lot below points at one of them by id.
        await context.SaveChangesAsync(cancellationToken);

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
                Name = "Pen Pot",
                Description = "White ceramic pot for pens, pencils and a pair of scissors.",
                Price = 16.0m,
                StockQuantity = 24,
                ImageUrl = "/images/products/pen-pot.jpg",
                CategoryId = categories["Desk"].Id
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
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "USB-C Cable",
                Description = "Braided USB-C to USB-C cable, one metre, 100 W.",
                Price = 12.0m,
                StockQuantity = 60,
                ImageUrl = "/images/products/usb-c-cable.jpg",
                CategoryId = categories["Desk"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Fountain Pen",
                Description = "Resin fountain pen with a medium steel nib and a converter.",
                Price = 46.0m,
                StockQuantity = 14,
                ImageUrl = "/images/products/fountain-pen.jpg",
                CategoryId = categories["Desk"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Notebook",
                Description = "A5 notebook, 160 pages of 100 gsm paper, lay-flat binding.",
                Price = 18.0m,
                StockQuantity = 40,
                ImageUrl = "/images/products/notebook.jpg",
                CategoryId = categories["Desk"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Ceramic Mug",
                Description = "Stoneware mug, 350 ml, matte glaze.",
                Price = 14.0m,
                StockQuantity = 45,
                ImageUrl = "/images/products/ceramic-mug.jpg",
                CategoryId = categories["Home"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Terracotta Planter",
                Description = "Hand-thrown terracotta pot, 14 cm, with a drainage hole.",
                Price = 22.0m,
                StockQuantity = 26,
                ImageUrl = "/images/products/terracotta-planter.jpg",
                CategoryId = categories["Home"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Cutting Board",
                Description = "Oak cutting board, 38 by 24 cm, oiled finish.",
                Price = 34.0m,
                StockQuantity = 18,
                ImageUrl = "/images/products/cutting-board.jpg",
                CategoryId = categories["Home"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Scented Candle",
                Description = "Soy wax candle in a ribbed glass, 40 hours.",
                Price = 26.0m,
                StockQuantity = 30,
                ImageUrl = "/images/products/scented-candle.jpg",
                CategoryId = categories["Home"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Canvas Tote",
                Description = "Heavy cotton canvas tote with a flat base.",
                Price = 19.0m,
                StockQuantity = 50,
                ImageUrl = "/images/products/tote-bag.jpg",
                CategoryId = categories["Home"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Umbrella",
                Description = "Compact umbrella with a fibreglass frame.",
                Price = 28.0m,
                StockQuantity = 22,
                ImageUrl = "/images/products/umbrella.jpg",
                CategoryId = categories["Home"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Sunglasses",
                Description = "Acetate sunglasses with polarised lenses.",
                Price = 58.0m,
                StockQuantity = 16,
                ImageUrl = "/images/products/sunglasses.jpg",
                CategoryId = categories["Home"].Id
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Backpack",
                Description = "22 litre daypack, water-resistant, with a padded laptop sleeve.",
                Price = 72.0m,
                StockQuantity = 12,
                ImageUrl = "/images/products/backpack.jpg",
                CategoryId = categories["Home"].Id
            },
        };

        // Load by list rather than a dictionary: a duplicate name from an interrupted run must not stop the app.
        var all = await context.Set<Product>().ToListAsync(cancellationToken);
        var existing = new Dictionary<string, Product>();

        foreach (var group in all.GroupBy(product => product.Name))
        {
            var keep = group.First();
            existing[keep.Name] = keep;

            foreach (var duplicate in group.Skip(1))
            {
                context.Remove(duplicate);
            }
        }

        // A lot that was renamed keeps its row, so anything that already points at it still resolves.
        var renames = new Dictionary<string, string> { ["Monitor Riser"] = "Pen Pot" };

        foreach (var (was, now) in renames)
        {
            if (existing.TryGetValue(was, out var renamed) && !existing.ContainsKey(now))
            {
                renamed.Name = now;
                context.Update(renamed);
                existing.Remove(was);
                existing[now] = renamed;
            }
        }


        foreach (var product in products)
        {
            if (!existing.TryGetValue(product.Name, out var current))
            {
                context.Add(product);
                continue;
            }

            // The seed is the catalogue's source of truth, so an existing row follows it:
            // its photo, and the category the catalogue files it under.
            var changed = false;

            if (current.ImageUrl != product.ImageUrl)
            {
                current.ImageUrl = product.ImageUrl;
                changed = true;
            }

            if (current.CategoryId != product.CategoryId)
            {
                current.CategoryId = product.CategoryId;
                changed = true;
            }

            if (changed)
            {
                context.Update(current);
            }
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
