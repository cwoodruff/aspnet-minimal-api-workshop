using Roastery.Api.Contracts;
using Roastery.Api.Data;
using Roastery.Api.Models;

namespace Roastery.Api.Services;

/// <summary>Lab 1 catalog. Replaced by EfProductCatalog in Lab 2.</summary>
public class InMemoryProductCatalog : IProductCatalog
{
    private readonly List<Product> _products;
    private readonly Lock _lock = new();

    public InMemoryProductCatalog()
    {
        _products = Seed.Products
            .Select((p, i) => new Product
            {
                Id = i + 1,
                Name = p.Name,
                Roast = Enum.Parse<Roast>(p.Roast),
                Price = p.Price,
                StockQuantity = p.Stock
            })
            .ToList();
    }

    public Task<IReadOnlyList<Product>> ListAsync(string? roast, bool? inStock, CancellationToken ct)
    {
        lock (_lock)
        {
            IEnumerable<Product> query = _products;
            if (roast is not null && Enum.TryParse<Roast>(roast, true, out var r))
                query = query.Where(p => p.Roast == r);
            if (inStock is true)
                query = query.Where(p => p.StockQuantity > 0);
            return Task.FromResult<IReadOnlyList<Product>>(query.ToList());
        }
    }

    public Task<Product?> FindAsync(int id, CancellationToken ct)
    {
        lock (_lock) return Task.FromResult(_products.FirstOrDefault(p => p.Id == id));
    }

    public Task<Product> AddAsync(CreateProductRequest request, CancellationToken ct)
    {
        lock (_lock)
        {
            var product = new Product
            {
                Id = _products.Count == 0 ? 1 : _products.Max(p => p.Id) + 1,
                Name = request.Name,
                Roast = Enum.Parse<Roast>(request.Roast, true),
                Price = request.Price,
                StockQuantity = request.StockQuantity
            };
            _products.Add(product);
            return Task.FromResult(product);
        }
    }
}
