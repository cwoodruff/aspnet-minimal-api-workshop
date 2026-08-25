using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Roastery.Tests;

/// <summary>
/// Reads the desired identity from the X-Test-User header:
///   "staff"       -> a Staff-role principal
///   "customer:1"  -> a customer principal with customer_id = 1
/// No header means anonymous.
/// </summary>
public class TestAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "Test";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("X-Test-User", out var raw) || string.IsNullOrWhiteSpace(raw))
            return Task.FromResult(AuthenticateResult.NoResult());

        var spec = raw.ToString();
        var claims = new List<Claim> { new(ClaimTypes.Name, spec) };

        if (spec == "staff")
        {
            claims.Add(new Claim(ClaimTypes.Role, "Staff"));
        }
        else if (spec.StartsWith("customer:"))
        {
            claims.Add(new Claim("customer_id", spec["customer:".Length..]));
        }

        var identity = new ClaimsIdentity(claims, SchemeName);
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}

public static class TestClientExtensions
{
    public static HttpClient AsStaff(this HttpClient client)
    {
        client.DefaultRequestHeaders.Remove("X-Test-User");
        client.DefaultRequestHeaders.Add("X-Test-User", "staff");
        return client;
    }

    public static HttpClient AsCustomer(this HttpClient client, int customerId)
    {
        client.DefaultRequestHeaders.Remove("X-Test-User");
        client.DefaultRequestHeaders.Add("X-Test-User", $"customer:{customerId}");
        return client;
    }
}
