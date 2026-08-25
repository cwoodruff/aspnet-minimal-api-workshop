namespace Roastery.Api.Options;

public class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Issuer { get; set; } = "roastery";
    public string Audience { get; set; } = "roastery";
    public string SigningKey { get; set; } = "";
    public int LifetimeMinutes { get; set; } = 60;
}
