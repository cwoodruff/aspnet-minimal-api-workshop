using System.Security.Claims;
using System.Threading.Channels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Roastery.Api.Contracts;
using Roastery.Api.Data;
using Roastery.Api.Background;
using Roastery.Api.Domain;
using Roastery.Api.Payments;
using Roastery.Api.Models;
using Roastery.Api.Services;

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
        CreateOrderRequest request, ClaimsPrincipal user, RoasteryDbContext db,
        IProductPricing pricing, PaymentClient payments, TimeProvider clock, CancellationToken ct)
    {
        // Identity comes from the token, never the request body (OWASP API1). No customer record, no orders.
        if (!int.TryParse(user.FindFirstValue("customer_id"), out var customerId))
            return TypedResults.Forbid();

        var errors = new Dictionary<string, string[]>();
        var priced = new Dictionary<int, Product>();
        foreach (var (line, i) in request.Lines.Select((l, i) => (l, i)))
        {
            var product = await pricing.GetAsync(line.ProductId, ct);
            if (product is null)
                errors[$"Lines[{i}].ProductId"] = ["Unknown product."];
            else if (product.StockQuantity < line.Quantity)
                errors[$"Lines[{i}].Quantity"] = [$"Only {product.StockQuantity} in stock."];
            else
                priced[line.ProductId] = product;
        }
        if (errors.Count > 0) return TypedResults.ValidationProblem(errors);

        var order = new Order
        {
            CustomerId = customerId,
            PlacedAt = clock.GetUtcNow(),
            Lines = request.Lines.Select(l => new OrderLine
            {
                ProductId = l.ProductId, Quantity = l.Quantity, UnitPrice = priced[l.ProductId].Price
            }).ToList()
        };
        order.Total = order.Lines.Sum(l => l.Quantity * l.UnitPrice);

        // Charge through the resilient payment client before committing the order.
        await payments.ChargeAsync(order.Total, ct);

        // Decrement stock on the tracked entities.
        var trackedIds = order.Lines.Select(l => l.ProductId).ToList();
        var tracked = await db.Products.Where(p => trackedIds.Contains(p.Id)).ToListAsync(ct);
        foreach (var line in order.Lines)
            tracked.First(p => p.Id == line.ProductId).StockQuantity -= line.Quantity;

        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);
        return TypedResults.CreatedAtRoute(order.ToDto(), "GetOrder", new { id = order.Id });
    }

    static async Task<Results<Ok<OrderDto>, NotFound, ValidationProblem>> ChangeStatus(
        int id, ChangeOrderStatusRequest request, RoasteryDbContext db,
        Channel<OrderReadyMessage> notifications, CancellationToken ct)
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

        if (target == OrderStatus.Ready)
        {
            var email = await db.Customers.Where(c => c.Id == order.CustomerId)
                                          .Select(c => c.Email).FirstAsync(ct);
            await notifications.Writer.WriteAsync(new OrderReadyMessage(order.Id, email), ct);
        }

        return TypedResults.Ok(order.ToDto());
    }
}
