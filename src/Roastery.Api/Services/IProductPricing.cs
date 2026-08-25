using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Roastery.Api.Data;
using Roastery.Api.Models;

namespace Roastery.Api.Services;

public interface IProductPricing
{
    Task<Product?> GetAsync(int productId, CancellationToken ct);
}

/// <summary>Caches product lookups used for order pricing, with stampede protection.</summary>
public class HybridCacheProductPricing(HybridCache cache, RoasteryDbContext db) : IProductPricing
{
    public async Task<Product?> GetAsync(int productId, CancellationToken ct) =>
        await cache.GetOrCreateAsync(
            $"product:{productId}",
            async token => await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == productId, token),
            new HybridCacheEntryOptions { Expiration = TimeSpan.FromMinutes(5) },
            tags: ["products"],
            cancellationToken: ct);
}
