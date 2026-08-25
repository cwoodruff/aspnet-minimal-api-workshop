using Microsoft.AspNetCore.Http.HttpResults;
using Roastery.Api.Contracts;
using Roastery.Api.Services;

namespace Roastery.Api.Endpoints;

public record ProductDtoV2(int Id, string Name, string Roast, decimal Price, bool InStock, string Origin);

public static class ProductEndpointsV2
{
    public static IEndpointRouteBuilder MapProductEndpointsV2(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/products").WithTags("Products")
           .MapGet("/{id:int}", GetProductV2).WithName("GetProductV2");
        return app;
    }

    static async Task<Results<Ok<ProductDtoV2>, NotFound>> GetProductV2(
        int id, IProductCatalog catalog, CancellationToken ct)
    {
        var product = await catalog.FindAsync(id, ct);
        if (product is null) return TypedResults.NotFound();

        var dto = product.ToDto();
        // v2 adds a (placeholder) Origin field; the roast name derives a plausible origin.
        var origin = product.Name.Split(' ').FirstOrDefault() ?? "Unknown";
        return TypedResults.Ok(new ProductDtoV2(dto.Id, dto.Name, dto.Roast, dto.Price, dto.InStock, origin));
    }
}
