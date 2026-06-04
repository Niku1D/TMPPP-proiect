using FlowerShop.Models.Enums;

namespace FlowerShop.Patterns.Behavioral;

// B3 State: enforces legal OrderStatus transitions.
public class OrderStateMachine
{
    private static readonly Dictionary<OrderStatus, HashSet<OrderStatus>> Allowed = new()
    {
        [OrderStatus.Pending] = [OrderStatus.Processing, OrderStatus.Cancelled],
        [OrderStatus.Processing] = [OrderStatus.Shipped, OrderStatus.Cancelled],
        [OrderStatus.Shipped] = [OrderStatus.Delivered],
        [OrderStatus.Delivered] = [],
        [OrderStatus.Cancelled] = []
    };

    public bool CanTransition(OrderStatus from, OrderStatus to) =>
        Allowed.TryGetValue(from, out var set) && set.Contains(to);

    public IEnumerable<OrderStatus> NextStates(OrderStatus from) =>
        Allowed.TryGetValue(from, out var set) ? set : Enumerable.Empty<OrderStatus>();

    public void Transition(ref OrderStatus current, OrderStatus next)
    {
        if (!CanTransition(current, next))
            throw new InvalidOperationException($"Cannot move order from {current} to {next}.");
        current = next;
    }
}
