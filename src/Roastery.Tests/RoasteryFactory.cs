using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Roastery.Api.Data;
using Roastery.Api.Payments;

namespace Roastery.Tests;

/// <summary>
/// Boots the real API in memory with two substitutions: an in-memory SQLite database
/// and a test authentication scheme driven by the X-Test-User header. Everything else,
/// routing, validation, filters, and the authorization policies, runs unchanged.
/// </summary>
public class RoasteryFactory : WebApplicationFactory<Program>
{
    private SqliteConnection _connection = null!;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Swap the SQLite file for a private in-memory database kept open for the app's lifetime.
            services.RemoveAll<DbContextOptions<RoasteryDbContext>>();
            services.RemoveAll<RoasteryDbContext>();
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();
            services.AddDbContext<RoasteryDbContext>(o => o.UseSqlite(_connection));

            // Replace the flaky payment client with one that always succeeds.
            services.RemoveAll<PaymentClient>();
            services.AddScoped(_ => (PaymentClient)new AlwaysApprovePaymentClient());

            // Add a test auth scheme and make it the default.
            services.AddAuthentication(TestAuthHandler.SchemeName)
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { });

            var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<RoasteryDbContext>();
            db.Database.EnsureCreated();
            Seed.RunAsync(db).GetAwaiter().GetResult();
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _connection?.Dispose();
    }
}
