using System.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Roastery.Api.Contracts;
using Roastery.Api.Services;

namespace Roastery.Api.Endpoints;

public static class ProductEndpoints
{
    public static RouteGroupBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products").WithTags("Products");

        group.MapGet("/", GetProducts)
             .WithName("GetProducts")
             .WithSummary("List products, optionally filtered by roast and stock.");

        group.MapGet("/{id:int}", GetProduct)
             .WithName("GetProduct")
             .WithSummary("Get a single product.");

        group.MapPost("/", CreateProduct)
             .WithName("CreateProduct")
             .WithSummary("Add a product to the menu.");

        // Endpoint filters run after routing and binding, inside any middleware.
        group.AddEndpointFilter(async (context, next) =>
        {
            var sw = Stopwatch.StartNew();
            var result = await next(context);
            context.HttpContext.Response.Headers["X-Elapsed-Ms"] = sw.ElapsedMilliseconds.ToString();
            return result;
        });

        return group;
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
        CreateProductRequest request, IProductCatalog catalog, CancellationToken ct)
    {
        var product = await catalog.AddAsync(request, ct);
        return TypedResults.CreatedAtRoute(product.ToDto(), "GetProduct", new { id = product.Id });
    }
}
