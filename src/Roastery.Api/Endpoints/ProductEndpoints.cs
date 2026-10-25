using System.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Roastery.Api.Contracts;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Caching.Hybrid;
using Roastery.Api.Services;

namespace Roastery.Api.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var products = app.MapGroup("/api/products").WithTags("Products");
        products.AddEndpointFilter(TimingFilter);

        products.MapGet("/", GetProducts).WithName("GetProducts")
                .CacheOutput("Products")
                .WithSummary("List products, optionally filtered by roast and stock.");
        products.MapGet("/{id:int}", GetProduct).WithName("GetProduct")
                .CacheOutput("Products");

        // Staff-only writes. Applying the policy to the sub-group means any endpoint
        // added here later is protected by default.
        var staff = products.MapGroup("/").RequireAuthorization("Staff");
        staff.MapPost("/", CreateProduct).WithName("CreateProduct");
        staff.MapPut("/{id:int}", UpdateProduct).WithName("UpdateProduct");
        staff.MapDelete("/{id:int}", DeleteProduct).WithName("DeleteProduct");

        return app;
    }

    static async ValueTask<object?> TimingFilter(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var sw = Stopwatch.StartNew();
        var result = await next(context);
        context.HttpContext.Response.Headers["X-Elapsed-Ms"] = sw.ElapsedMilliseconds.ToString();
        return result;
    }

    static async Task<Ok<List<ProductDto>>> GetProducts(
        [AsParameters] ProductQuery query, IProductCatalog catalog, CancellationToken ct)
    {
        var products = await catalog.ListAsync(query.Roast, query.InStock, ct);
        return TypedResults.Ok(products.Select(p => p.ToDto()).ToList());
    }

    static async Task<Results<Ok<ProductDto>, NotFound>> GetProduct(
        int id, IProductCatalog catalog, CancellationToken ct)
    {
        var product = await catalog.FindAsync(id, ct);
        return product is null ? TypedResults.NotFound() : TypedResults.Ok(product.ToDto());
    }

    static async Task<CreatedAtRoute<ProductDto>> CreateProduct(
        CreateProductRequest request, IProductCatalog catalog, IOutputCacheStore cache, HybridCache hybrid, CancellationToken ct)
    {
        var product = await catalog.AddAsync(request, ct);
        await cache.EvictByTagAsync("products", ct);
        await hybrid.RemoveByTagAsync("products", ct);
        return TypedResults.CreatedAtRoute(product.ToDto(), "GetProduct", new { id = product.Id });
    }

    static async Task<Results<Ok<ProductDto>, NotFound>> UpdateProduct(
        int id, CreateProductRequest request, IProductCatalog catalog, IOutputCacheStore cache, HybridCache hybrid, CancellationToken ct)
    {
        var updated = await catalog.UpdateAsync(id, request, ct);
        if (updated is null) return TypedResults.NotFound();
        await cache.EvictByTagAsync("products", ct);
        await hybrid.RemoveByTagAsync("products", ct);
        return TypedResults.Ok(updated.ToDto());
    }

    static async Task<Results<NoContent, NotFound>> DeleteProduct(
        int id, IProductCatalog catalog, IOutputCacheStore cache, HybridCache hybrid, CancellationToken ct)
    {
        var removed = await catalog.RemoveAsync(id, ct);
        if (!removed) return TypedResults.NotFound();
        await cache.EvictByTagAsync("products", ct);
        await hybrid.RemoveByTagAsync("products", ct);
        return TypedResults.NoContent();
    }
}
