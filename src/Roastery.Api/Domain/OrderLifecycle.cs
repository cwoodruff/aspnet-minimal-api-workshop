using Roastery.Api.Models;

namespace Roastery.Api.Domain;

public static class OrderLifecycle
{
    private static readonly Dictionary<OrderStatus, OrderStatus[]> Allowed = new()
    {
        [OrderStatus.Pending]  = [OrderStatus.Roasting, OrderStatus.Cancelled],
        [OrderStatus.Roasting] = [OrderStatus.Ready],
        [OrderStatus.Ready]    = [OrderStatus.PickedUp],
    };

    public static bool CanTransition(OrderStatus from, OrderStatus to) =>
        Allowed.TryGetValue(from, out var next) && next.Contains(to);
}

public class InvalidOrderTransitionException(OrderStatus from, OrderStatus to)
    : Exception($"An order cannot move from {from} to {to}.")
{
    public OrderStatus From { get; } = from;
    public OrderStatus To { get; } = to;
}
