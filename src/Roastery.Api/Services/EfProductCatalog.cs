using Microsoft.EntityFrameworkCore;
using Roastery.Api.Contracts;
using Roastery.Api.Data;
using Roastery.Api.Models;

namespace Roastery.Api.Services;

/// <summary>Lab 2 catalog: same interface as Lab 1, now backed by EF Core.</summary>
public class EfProductCatalog(RoasteryDbContext db) : IProductCatalog
{
    public async Task<IReadOnlyList<Product>> ListAsync(string? roast, bool? inStock, CancellationToken ct)
    {
        var query = db.Products.AsNoTracking();
        if (roast is not null && Enum.TryParse<Roast>(roast, true, out var r))
            query = query.Where(p => p.Roast == r);
        if (inStock is true)
            query = query.Where(p => p.StockQuantity > 0);
        return await query.OrderBy(p => p.Id).ToListAsync(ct);
    }

    public Task<Product?> FindAsync(int id, CancellationToken ct) =>
        db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<Product> AddAsync(CreateProductRequest request, CancellationToken ct)
    {
        var product = new Product
        {
            Name = request.Name,
            Roast = Enum.Parse<Roast>(request.Roast, true),
            Price = request.Price,
            StockQuantity = request.StockQuantity
        };
        db.Products.Add(product);
        await db.SaveChangesAsync(ct);
        return product;
    }

    public async Task<Product?> UpdateAsync(int id, CreateProductRequest request, CancellationToken ct)
    {
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (product is null) return null;

        product.Name = request.Name;
        product.Roast = Enum.Parse<Roast>(request.Roast, true);
        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;
        await db.SaveChangesAsync(ct);
        return product;
    }

    public async Task<bool> RemoveAsync(int id, CancellationToken ct)
    {
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (product is null) return false;
        db.Products.Remove(product);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
