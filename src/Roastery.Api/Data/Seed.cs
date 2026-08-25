using Microsoft.EntityFrameworkCore;
using Roastery.Api.Models;

namespace Roastery.Api.Data;

/// <summary>
/// Seed data shared by every lab. Lab 1 used it for the in-memory catalog;
/// from Lab 2 onward it is loaded into SQLite at startup in Development.
/// </summary>
public static class Seed
{
    public static readonly (string Name, string Roast, decimal Price, int Stock)[] Products =
    [
        ("Ethiopia Yirgacheffe", "Light",  18.50m, 24),
        ("Colombia Huila",       "Medium", 16.00m, 40),
        ("Sumatra Mandheling",   "Dark",   17.25m, 12),
        ("Guatemala Antigua",    "Medium", 16.75m, 0),
        ("House Espresso Blend", "Dark",   15.00m, 60),
    ];

    public static readonly (string Name, string Email)[] Customers =
    [
        ("Sam Rivera", "sam@example.com"),
        ("Jordan Lee", "jordan@example.com"),
    ];

    public static async Task RunAsync(RoasteryDbContext db, CancellationToken ct = default)
    {
        if (!await db.Products.AnyAsync(ct))
        {
            db.Products.AddRange(Products.Select(p => new Product
            {
                Name = p.Name, Roast = Enum.Parse<Roast>(p.Roast), Price = p.Price, StockQuantity = p.Stock
            }));
        }

        if (!await db.Customers.AnyAsync(ct))
        {
            db.Customers.AddRange(Customers.Select(c => new Customer { Name = c.Name, Email = c.Email }));
        }

        await db.SaveChangesAsync(ct);

        if (!await db.Orders.AnyAsync(ct))
        {
            // One order per seed customer so Module 3 has "someone else's order" to test against.
            var products = await db.Products.OrderBy(p => p.Id).Take(2).ToListAsync(ct);
            var customers = await db.Customers.OrderBy(c => c.Id).ToListAsync(ct);
            foreach (var customer in customers)
            {
                var line = new OrderLine { ProductId = products[0].Id, Quantity = 1, UnitPrice = products[0].Price };
                db.Orders.Add(new Order
                {
                    CustomerId = customer.Id,
                    PlacedAt = DateTimeOffset.UtcNow.AddDays(-1),
                    Lines = [line],
                    Total = line.Quantity * line.UnitPrice
                });
            }
            await db.SaveChangesAsync(ct);
        }
    }
}
