using Roastery.Api.Contracts;
using Roastery.Api.Models;

namespace Roastery.Api.Services;

public interface IProductCatalog
{
    Task<IReadOnlyList<Product>> ListAsync(string? roast, bool? inStock, CancellationToken ct);
    Task<Product?> FindAsync(int id, CancellationToken ct);
    Task<Product> AddAsync(CreateProductRequest request, CancellationToken ct);
    Task<Product?> UpdateAsync(int id, CreateProductRequest request, CancellationToken ct);
    Task<bool> RemoveAsync(int id, CancellationToken ct);
}
