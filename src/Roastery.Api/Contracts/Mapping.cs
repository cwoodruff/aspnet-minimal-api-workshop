using Roastery.Api.Models;

namespace Roastery.Api.Contracts;

public static class Mapping
{
    public static ProductDto ToDto(this Product p) =>
        new(p.Id, p.Name, p.Roast.ToString(), p.Price, p.StockQuantity > 0);

    public static OrderDto ToDto(this Order o) =>
        new(o.Id, o.CustomerId, o.Status.ToString(), o.Total, o.PlacedAt,
            o.Lines.Select(l => new OrderLineDto(l.ProductId, l.Quantity, l.UnitPrice, l.Quantity * l.UnitPrice)).ToList());
}
