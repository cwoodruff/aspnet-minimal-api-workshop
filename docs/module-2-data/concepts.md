---
order: 2
icon: book
label: Concepts
---
# Module 2: Data, Validation, and the Shape of a Good API

**10:45 AM – 12:00 PM** · Concepts 25 min · [Lab](lab.md) 45 min

[▶ **Present this module**](../slides/module-2.html)

## Learning objectives

By the end of this module you can persist the domain with EF Core and SQLite, separate entities from contracts, validate input using ASP.NET Core's built-in validation support, return consistent `ProblemDetails` errors, and page a collection properly.

## The DbContext

```csharp
public class RoasteryDbContext(DbContextOptions<RoasteryDbContext> options) : DbContext(options)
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
```

```csharp
builder.Services.AddDbContext<RoasteryDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Roastery")));
```

Keep entity configuration out of the entities themselves. One `IEntityTypeConfiguration<T>` class per entity keeps the model readable and the entities free of persistence attributes.

```csharp
public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.Property(o => o.Total).HasPrecision(10, 2);
        builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
        // SQLite cannot sort DateTimeOffset columns; store UTC ticks so ORDER BY PlacedAt works.
        builder.Property(o => o.PlacedAt)
               .HasConversion(v => v.UtcTicks, v => new DateTimeOffset(v, TimeSpan.Zero));
        builder.HasMany(o => o.Lines).WithOne().HasForeignKey(l => l.OrderId);
        builder.HasIndex(o => new { o.CustomerId, o.PlacedAt });
    }
}
```

### SQLite's type limits

SQLite has no native `decimal` or `DateTimeOffset` type, so EF Core stores both as `TEXT`. Reading, writing, and equality work for both. EF Core also translates ordering and comparisons for `decimal`, but not for `DateTimeOffset`. `HasPrecision(10, 2)` still documents intent (and matters on SQL Server), but SQLite ignores it. The `PlacedAt` conversion above stores UTC ticks as an `INTEGER` so `OrderByDescending(o => o.PlacedAt)` works. Without it the paged list throws at runtime.

### Watching the SQL

Set `"Microsoft.EntityFrameworkCore.Database.Command": "Information"` under `Logging:LogLevel` in `appsettings.Development.json` and every command EF Core sends appears in the console. It is the fastest way to catch an N+1 or a missing projection.

## Migrations, even in a workshop

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Each migration gets a timestamped ID, such as `20261230130217_InitialCreate`. Since EF Core 11 the generated class is named after the full ID, `_20261230130217_InitialCreate`; earlier versions used only `InitialCreate`.

Migrations are the record of how your schema got to where it is. `EnsureCreated()` is faster to type and impossible to evolve. For development convenience, apply pending migrations at startup, but only in development:

```csharp
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<RoasteryDbContext>();
    await db.Database.MigrateAsync();
    await Seed.RunAsync(db);
}
```

## Entities are not contracts

Returning an entity from an endpoint couples your database schema to your public API and, with navigation properties, produces JSON cycles. Request and response types are records, and mapping is a few extension methods; no library is needed at this scale.

```csharp
public record OrderDto(int Id, int CustomerId, string Status, decimal Total, DateTimeOffset PlacedAt,
                       IReadOnlyList<OrderLineDto> Lines);

public record OrderLineDto(int ProductId, int Quantity, decimal UnitPrice, decimal LineTotal);

public record OrderSummaryDto(int Id, int CustomerId, string Status, decimal Total, DateTimeOffset PlacedAt);

public record CreateOrderRequest(
    [property: Required, MinLength(1)] List<OrderLineRequest> Lines);

public record OrderLineRequest(
    [property: Range(1, int.MaxValue)] int ProductId,
    [property: Range(1, 50)] int Quantity);
```

## Built-in validation

Minimal APIs have had built-in validation since .NET 10. Turn it on once, and every handler parameter that carries `DataAnnotations` is validated before the handler runs:

```csharp
builder.Services.AddValidation();
```

A failing request gets a `400` with a `ValidationProblemDetails` body listing each error by property name. For cross-field rules, implement `IValidatableObject` on the request record:

```csharp
public record CreateOrderRequest(
    [property: Required, MinLength(1)] List<OrderLineRequest> Lines) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext _)
    {
        if (Lines is not null && Lines.GroupBy(l => l.ProductId).Any(g => g.Count() > 1))
            yield return new ValidationResult("Each product may appear only once.", [nameof(Lines)]);
    }
}
```

Annotations and `IValidatableObject` combine: the property attributes run first, and `Validate` runs only if they all pass, so a request never gets a pile of overlapping errors. Keep a `null` guard in `Validate` anyway; it is cheap, and the record may be validated by other code that does not stop early.

!!! tip
Validation runs on the handler's *parameters*. If you forget `AddValidation()`, the annotations are silently ignored and your handler receives whatever the client sent. The validation source generator only discovers types that appear as Minimal API parameters (and the types they contain); a type you validate some other way needs `[ValidatableType]`.
!!!

## One error shape for everything

`ProblemDetails` (RFC 9457) is the standard error body, and ASP.NET Core can produce it for every failure path: binding errors, validation, exceptions, and the ones you return yourself.

```csharp
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<BadRequestExceptionHandler>();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
// …
app.UseExceptionHandler();
app.UseStatusCodePages();
```

- `AddProblemDetails()` registers `IProblemDetailsService`, which validation, `TypedResults.ValidationProblem`, and your handlers all write through, so every body gets the same `type`, `title`, `status`, and `traceId`.
- `UseExceptionHandler()` runs the registered `IExceptionHandler`s in order until one returns `true`; anything unhandled becomes a `500` `ProblemDetails`.
- `UseStatusCodePages()` fills in empty error responses. `TypedResults.NotFound()` has no body; with this middleware the client still gets `application/problem+json`.
- In Development, `RouteHandlerOptions.ThrowOnBadRequest` is on, so a binding failure (`?page=abc`) throws `BadHttpRequestException` instead of returning a bare `400`. A small `BadRequestExceptionHandler` maps it to `ProblemDetails` like everything else.

```csharp
public class DomainExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        if (ex is not InvalidOrderTransitionException e) return false;

        ctx.Response.StatusCode = StatusCodes.Status409Conflict;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = ctx,
            ProblemDetails = new()
            {
                Title = "Invalid order transition",
                Detail = e.Message,
                Status = StatusCodes.Status409Conflict,
                Extensions = { ["from"] = e.From.ToString(), ["to"] = e.To.ToString() }
            }
        });
    }
}
```

For errors you can see coming, return them directly rather than throwing: `TypedResults.Problem(...)` or `TypedResults.ValidationProblem(...)`. The lab uses both approaches so you can compare them.

## Two small bindings worth knowing

**`[AsParameters]`** binds a record's properties as if each were its own handler parameter. `ListOrders([AsParameters] OrderQuery query, …)` reads `page`, `pageSize`, and `status` from the query string, and the record's default values (`Page = 1, PageSize = 20`) apply when they are absent.

**`TimeProvider`** is the framework's abstraction over "now". Register `TimeProvider.System` as a singleton and inject it instead of calling `DateTimeOffset.UtcNow`; a test can swap in a fake clock and assert exact timestamps.

## Paging and projection

Three rules keep list endpoints fast:

1. **Project before you materialize.** `Select` into the DTO, then `ToListAsync`. EF Core translates that into a query that fetches only the columns you need.
2. **Read-only queries use `AsNoTracking()`.** Tracking costs memory and time and buys nothing when you are not going to call `SaveChanges`.
3. **Never return an unbounded list.** Take a `page` and `pageSize`, clamp `pageSize`, and return a small envelope.

```csharp
public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);

var query = db.Orders.AsNoTracking()
    .Where(o => status == null || o.Status == status)
    .OrderByDescending(o => o.PlacedAt);

var total = await query.CountAsync(ct);
var items = await query
    .Skip((page - 1) * pageSize).Take(pageSize)
    .Select(o => new OrderSummaryDto(o.Id, o.CustomerId, o.Status.ToString(), o.Total, o.PlacedAt))
    .ToListAsync(ct);
```

The N+1 trap: loading orders, then touching `order.Lines` inside a loop, issues one query per order. Either `Include` the lines when you need them or project to a shape that includes them in one query.

## Concurrency in one slide

Two baristas update the same order at the same time. Without a concurrency token the last write silently wins. Add one:

```csharp
public byte[] RowVersion { get; set; } = [];
// configuration:
builder.Property(o => o.RowVersion).IsRowVersion();
```

On SQLite, `IsRowVersion()` needs a small trigger that the EF Core docs describe; the stretch goal walks through it. When a conflict happens, EF Core throws `DbUpdateConcurrencyException`, and you translate it to a `409`.

## Head to the lab

[Lab 2: Real Orders in a Real Database](lab.md)
