namespace Roastery.Api.Data;

/// <summary>
/// Seed data shared by every lab. Lab 1 uses it for the in-memory catalog;
/// Lab 2 loads it into SQLite.
/// </summary>
public static class Seed
{
    public static readonly (string Name, string Roast, decimal Price, int Stock)[] Products =
    [
        ("Ethiopia Yirgacheffe", "Light",  18.50m, 24),
        ("Colombia Huila",       "Medium", 16.00m, 40),
        ("Sumatra Mandheling",   "Dark",   17.25m, 12),
        ("Guatemala Antigua",    "Medium", 16.75m, 0),
        ("House Espresso Blend", "Dark",   15.00m, 60),
    ];

    public static readonly (string Name, string Email)[] Customers =
    [
        ("Sam Rivera", "sam@example.com"),
        ("Jordan Lee", "jordan@example.com"),
    ];
}
