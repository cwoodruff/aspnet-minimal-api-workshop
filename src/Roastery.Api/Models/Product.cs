namespace Roastery.Api.Models;

public enum Roast { Light, Medium, Dark }

public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public Roast Roast { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}
