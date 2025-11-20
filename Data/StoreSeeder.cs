using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using WebApplication1.Models;

namespace WebApplication1.Data;

public static class StoreSeeder
{
    public static async Task SeedAsync(StoreDbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Customers.AnyAsync(cancellationToken))
        {
            return;
        }

        var customers = new[]
        {
            new Customer
            {
                FullName = "Іван Петренко",
                BirthDate = new DateOnly(1990, 5, 20),
                RegisteredAt = new DateOnly(2020, 1, 15)
            },
            new Customer
            {
                FullName = "Олена Сидоренко",
                BirthDate = new DateOnly(1985, 11, 20),
                RegisteredAt = new DateOnly(2019, 3, 2)
            },
            new Customer
            {
                FullName = "Марія Коваленко",
                BirthDate = new DateOnly(1995, 5, 20),
                RegisteredAt = new DateOnly(2021, 7, 30)
            }
        };

        var products = new[]
        {
            new Product { Name = "Ноутбук", Category = "Електроніка", Sku = "NBK-001", Price = 42000m },
            new Product { Name = "Смартфон", Category = "Електроніка", Sku = "SMR-002", Price = 28000m },
            new Product { Name = "Кавоварка", Category = "Побутова техніка", Sku = "COF-003", Price = 6500m },
            new Product { Name = "Кросівки", Category = "Одяг та взуття", Sku = "SHO-004", Price = 3500m }
        };

        var purchases = new List<Purchase>();

        var now = DateTime.UtcNow;

        purchases.Add(new Purchase
        {
            Number = "ORD-1001",
            Customer = customers[0],
            PurchasedAt = now.AddDays(-2),
            TotalAmount = 42000m,
            Items =
            {
                new PurchaseItem
                {
                    Product = products[0],
                    Quantity = 1,
                    UnitPrice = products[0].Price
                }
            }
        });

        purchases.Add(new Purchase
        {
            Number = "ORD-1002",
            Customer = customers[1],
            PurchasedAt = now.AddDays(-5),
            TotalAmount = 31500m,
            Items =
            {
                new PurchaseItem
                {
                    Product = products[2],
                    Quantity = 1,
                    UnitPrice = products[2].Price
                },
                new PurchaseItem
                {
                    Product = products[3],
                    Quantity = 3,
                    UnitPrice = products[3].Price
                }
            }
        });

        purchases.Add(new Purchase
        {
            Number = "ORD-1003",
            Customer = customers[2],
            PurchasedAt = now.AddDays(-15),
            TotalAmount = 28000m,
            Items =
            {
                new PurchaseItem
                {
                    Product = products[1],
                    Quantity = 1,
                    UnitPrice = products[1].Price
                }
            }
        });

        await context.Customers.AddRangeAsync(customers, cancellationToken);
        await context.Products.AddRangeAsync(products, cancellationToken);
        await context.Purchases.AddRangeAsync(purchases, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}

