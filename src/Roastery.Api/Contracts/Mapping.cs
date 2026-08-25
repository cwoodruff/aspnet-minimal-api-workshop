using Roastery.Api.Models;

namespace Roastery.Api.Contracts;

public static class Mapping
{
    public static ProductDto ToDto(this Product p) =>
        new(p.Id, p.Name, p.Roast.ToString(), p.Price, p.StockQuantity > 0);
}
