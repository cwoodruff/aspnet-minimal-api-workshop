using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Roastery.Api.Contracts;
using Roastery.Api.Data;
using Roastery.Api.Domain;
using Roastery.Api.Models;

namespace Roastery.Api.Endpoints;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        // The whole group requires an authenticated caller.
        var group = app.MapGroup("/api/orders").WithTags("Orders").RequireAuthorization();

        group.MapGet("/", ListOrders).WithName("ListOrders").WithSummary("List orders, paged.");
        group.MapGet("/{id:int}", GetOrder).WithName("GetOrder");
        group.MapPost("/", CreateOrder).WithName("CreateOrder").WithSummary("Place an order.");

        // Advancing an order's status is staff-only.
        group.MapPut("/{id:int}/status", ChangeStatus).WithName("ChangeOrderStatus")
             .RequireAuthorization("Staff")
             .WithSummary("Advance an order through its lifecycle (staff only).");

        return app;
    }

    static async Task<Ok<PagedResult<OrderSummaryDto>>> ListOrders(
        [AsParameters] OrderQuery query, ClaimsPrincipal user, RoasteryDbContext db, CancellationToken ct)
    {
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);
        OrderStatus? status = Enum.TryParse<OrderStatus>(query.Status, true, out var s) ? s : null;

        var orders = db.Orders.AsNoTracking()
            .Where(o => status == null || o.Status == status);

        // Customers see only their own orders; staff see everything.
        if (!user.IsInRole("Staff"))
        {
            // Fail closed: an account with no customer record (e.g. fresh from /register) sees nothing, not everything.
            if (!int.TryParse(user.FindFirstValue("customer_id"), out var cid))
                return TypedResults.Ok(new PagedResult<OrderSummaryDto>([], page, pageSize, 0));
            orders = orders.Where(o => o.CustomerId == cid);
        }

        var ordered = orders.OrderByDescending(o => o.PlacedAt);
        var total = await ordered.CountAsync(ct);
        var items = await ordered
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(o => new OrderSummaryDto(o.Id, o.CustomerId, o.Status.ToString(), o.Total, o.PlacedAt))
            .ToListAsync(ct);

        return TypedResults.Ok(new PagedResult<OrderSummaryDto>(items, page, pageSize, total));
    }

    static async Task<Results<Ok<OrderDto>, NotFound>> GetOrder(
        int id, ClaimsPrincipal user, RoasteryDbContext db, IAuthorizationService auth, CancellationToken ct)
    {
        var order = await db.Orders.AsNoTracking().Include(o => o.Lines).FirstOrDefaultAsync(o => o.Id == id, ct);
        if (order is null) return TypedResults.NotFound();

        var result = await auth.AuthorizeAsync(user, order, "OwnsOrder");
        // A customer asking for someone else's order gets 404, not 403: a 403 would confirm it exists.
        return result.Succeeded ? TypedResults.Ok(order.ToDto()) : TypedResults.NotFound();
    }

    static async Task<Results<CreatedAtRoute<OrderDto>, ValidationProblem, ForbidHttpResult>> CreateOrder(
        CreateOrderRequest request, ClaimsPrincipal user, RoasteryDbContext db, TimeProvider clock, CancellationToken ct)
    {
        // Identity comes from the token, never the request body (OWASP API1). No customer record, no orders.
        if (!int.TryParse(user.FindFirstValue("customer_id"), out var customerId))
            return TypedResults.Forbid();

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
            CustomerId = customerId,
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
