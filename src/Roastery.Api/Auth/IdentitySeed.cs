using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Roastery.Api.Data;
using Roastery.Api.Models;

namespace Roastery.Api.Auth;

/// <summary>Creates the Staff role and the three workshop accounts.</summary>
public static class IdentitySeed
{
    public static async Task RunAsync(IServiceProvider services, CancellationToken ct = default)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<RoasteryUser>>();
        var db = services.GetRequiredService<RoasteryDbContext>();

        if (!await roles.RoleExistsAsync("Staff"))
            await roles.CreateAsync(new IdentityRole("Staff"));

        await EnsureUser(users, "barista@roastery.dev", "Barista1!", role: "Staff");

        var sam = await db.Customers.FirstOrDefaultAsync(c => c.Email == "sam@example.com", ct);
        var jordan = await db.Customers.FirstOrDefaultAsync(c => c.Email == "jordan@example.com", ct);
        await EnsureUser(users, "sam@example.com", "Customer1!", customerId: sam?.Id);
        await EnsureUser(users, "jordan@example.com", "Customer1!", customerId: jordan?.Id);
    }

    private static async Task EnsureUser(
        UserManager<RoasteryUser> users, string email, string password, string? role = null, int? customerId = null)
    {
        if (await users.FindByEmailAsync(email) is not null) return;

        var user = new RoasteryUser { UserName = email, Email = email, EmailConfirmed = true, CustomerId = customerId };
        var result = await users.CreateAsync(user, password);
        if (result.Succeeded && role is not null)
            await users.AddToRoleAsync(user, role);
    }
}
