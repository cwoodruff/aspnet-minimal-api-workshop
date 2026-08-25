using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Roastery.Api.Models;

namespace Roastery.Api.Data;

public class RoasteryDbContext(DbContextOptions<RoasteryDbContext> options) : IdentityDbContext<RoasteryUser>(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RoasteryDbContext).Assembly);
    }
}
