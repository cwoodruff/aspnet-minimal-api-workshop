namespace Roastery.Api.Contracts;

public record ProductDto(int Id, string Name, string Roast, decimal Price, bool InStock);

public record CreateProductRequest(string Name, string Roast, decimal Price, int StockQuantity);

/// <summary>Query-string filters for the product list, bound with [AsParameters].</summary>
public record ProductQuery(string? Roast, bool? InStock);
