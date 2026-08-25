using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Roastery.Api.Models;
using Roastery.Api.Options;

namespace Roastery.Api.Endpoints;

public record TokenRequest(string Email, string Password);
public record TokenResponse(string AccessToken, string TokenType = "Bearer");

public static class AuthEndpoints
{
    public static RouteGroupBuilder MapTokenEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/token", IssueToken).WithName("IssueToken")
             .WithSummary("Exchange credentials for a JWT carrying role and customer_id claims.");
        return group;
    }

    static async Task<Results<Ok<TokenResponse>, UnauthorizedHttpResult>> IssueToken(
        TokenRequest request, UserManager<RoasteryUser> users, IOptions<JwtOptions> jwtOptions)
    {
        var user = await users.FindByEmailAsync(request.Email);
        if (user is null || !await users.CheckPasswordAsync(user, request.Password))
            return TypedResults.Unauthorized();

        var jwt = jwtOptions.Value;
        var roles = await users.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };
        if (user.CustomerId is int cid) claims.Add(new Claim("customer_id", cid.ToString()));
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey));
        var token = new JwtSecurityToken(
            issuer: jwt.Issuer, audience: jwt.Audience, claims: claims,
            expires: DateTime.UtcNow.AddMinutes(jwt.LifetimeMinutes),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        var encoded = new JwtSecurityTokenHandler().WriteToken(token);
        return TypedResults.Ok(new TokenResponse(encoded));
    }
}
