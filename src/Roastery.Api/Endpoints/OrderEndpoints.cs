using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Roastery.Api.Contracts;
using Roastery.Api.Data;
using Roastery.Api.Domain;
using Roastery.Api.Models;

namespace Roastery.Api.Endpoints;

public static class OrderEndpoints
{
    public static RouteGroupBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/orders").WithTags("Orders");

        group.MapGet("/", ListOrders).WithName("ListOrders").WithSummary("List orders, paged.");
        group.MapGet("/{id:int}", GetOrder).WithName("GetOrder");
        group.MapPost("/", CreateOrder).WithName("CreateOrder").WithSummary("Place an order.");
        group.MapPut("/{id:int}/status", ChangeStatus).WithName("ChangeOrderStatus")
             .WithSummary("Advance an order through its lifecycle.");

        return group;
    }

    static async Task<Ok<PagedResult<OrderSummaryDto>>> ListOrders(
        [AsParameters] OrderQuery query, RoasteryDbContext db, CancellationToken ct)
    {
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);
        OrderStatus? status = Enum.TryParse<OrderStatus>(query.Status, true, out var s) ? s : null;

        var orders = db.Orders.AsNoTracking()
            .Where(o => status == null || o.Status == status)
            .OrderByDescending(o => o.PlacedAt);

        var total = await orders.CountAsync(ct);
        var items = await orders
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(o => new OrderSummaryDto(o.Id, o.CustomerId, o.Status.ToString(), o.Total, o.PlacedAt))
            .ToListAsync(ct);

        return TypedResults.Ok(new PagedResult<OrderSummaryDto>(items, page, pageSize, total));
    }

    static async Task<Results<Ok<OrderDto>, NotFound>> GetOrder(int id, RoasteryDbContext db, CancellationToken ct)
    {
        var order = await db.Orders.AsNoTracking().Include(o => o.Lines).FirstOrDefaultAsync(o => o.Id == id, ct);
        return order is null ? TypedResults.NotFound() : TypedResults.Ok(order.ToDto());
    }

    static async Task<Results<CreatedAtRoute<OrderDto>, ValidationProblem>> CreateOrder(
        CreateOrderRequest request, RoasteryDbContext db, TimeProvider clock, CancellationToken ct)
    {
        var ids = request.Lines.Select(l => l.ProductId).ToList();
        var products = await db.Products.Where(p => ids.Contains(p.Id)).ToDictionaryAsync(p => p.Id, ct);

        var errors = new Dictionary<string, string[]>();
        foreach (var (line, i) in request.Lines.Select((l, i) => (l, i)))
        {
            if (!products.TryGetValue(line.ProductId, out var product))
                errors[$"Lines[{i}].ProductId"] = ["Unknown product."];
            else if (product.StockQuantity < line.Quantity)
                errors[$"Lines[{i}].Quantity"] = [$"Only {product.StockQuantity} in stock."];
        }
        if (errors.Count > 0) return TypedResults.ValidationProblem(errors);

        var order = new Order
        {
            CustomerId = 1, // TODO Module 3: read from the token's customer_id claim
            PlacedAt = clock.GetUtcNow(),
            Lines = request.Lines.Select(l => new OrderLine
            {
                ProductId = l.ProductId, Quantity = l.Quantity, UnitPrice = products[l.ProductId].Price
            }).ToList()
        };
        order.Total = order.Lines.Sum(l => l.Quantity * l.UnitPrice);
        foreach (var line in order.Lines) products[line.ProductId].StockQuantity -= line.Quantity;

        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);
        return TypedResults.CreatedAtRoute(order.ToDto(), "GetOrder", new { id = order.Id });
    }

    static async Task<Results<Ok<OrderDto>, NotFound, ValidationProblem>> ChangeStatus(
        int id, ChangeOrderStatusRequest request, RoasteryDbContext db, CancellationToken ct)
    {
        if (!Enum.TryParse<OrderStatus>(request.Status, true, out var target))
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(request.Status)] = [$"Unknown status '{request.Status}'."]
            });

        var order = await db.Orders.Include(o => o.Lines).FirstOrDefaultAsync(o => o.Id == id, ct);
        if (order is null) return TypedResults.NotFound();

        if (!OrderLifecycle.CanTransition(order.Status, target))
            throw new InvalidOrderTransitionException(order.Status, target);

        order.Status = target;
        await db.SaveChangesAsync(ct);
        return TypedResults.Ok(order.ToDto());
    }
}
