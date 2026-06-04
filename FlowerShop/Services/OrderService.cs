using FlowerShop.Models.Entities;
using FlowerShop.Models.Enums;
using FlowerShop.Patterns.Behavioral;
using FlowerShop.Patterns.Structural;
using FlowerShop.Repositories;

namespace FlowerShop.Services;

public interface IOrderService
{
    Task<OrderResult> PlaceAsync(int userId, string? discountCode);
    Task<Order?> GetAsync(int orderId);
    Task<List<Order>> GetForUserAsync(int userId);
    Task<List<Order>> GetAllAsync(OrderStatus? status);
    Task<(bool ok, string? error)> AdvanceStatusAsync(int orderId, OrderStatus newStatus);
    Task<(bool ok, string? error)> CancelByCustomerAsync(int userId, int orderId);
    Task<IEnumerable<OrderStatus>> NextStatesAsync(int orderId);

    Task<DashboardSnapshot> GetDashboardAsync();
}

public record DashboardSnapshot(
    int OrdersToday,
    decimal RevenueToday,
    int CustomersTotal,
    int ProductsTotal,
    List<Product> LowStock,
    List<Order> LatestOrders);

public class OrderService(
    OrderFacade facade,
    IOrderRepository orders,
    IProductRepository products,
    IUserRepository users,
    OrderStateMachine state) : IOrderService
{
    public Task<OrderResult> PlaceAsync(int userId, string? discountCode) => facade.PlaceOrderAsync(userId, discountCode);

    public Task<Order?> GetAsync(int orderId) => orders.GetByIdAsync(orderId);
    public Task<List<Order>> GetForUserAsync(int userId) => orders.GetByUserAsync(userId);
    public Task<List<Order>> GetAllAsync(OrderStatus? status) => orders.GetAllAsync(status);

    public async Task<(bool ok, string? error)> AdvanceStatusAsync(int orderId, OrderStatus newStatus)
    {
        var order = await orders.GetByIdAsync(orderId);
        if (order is null) return (false, "Order not found.");

        if (!state.CanTransition(order.Status, newStatus))
            return (false, $"Cannot move from {order.Status} to {newStatus}.");

        var status = order.Status;
        state.Transition(ref status, newStatus);
        order.Status = status;
        await orders.UpdateAsync(order);
        return (true, null);
    }

    public Task<(bool ok, string? error)> CancelByCustomerAsync(int userId, int orderId) =>
        facade.CancelByCustomerAsync(userId, orderId);

    public async Task<IEnumerable<OrderStatus>> NextStatesAsync(int orderId)
    {
        var order = await orders.GetByIdAsync(orderId);
        return order is null ? Enumerable.Empty<OrderStatus>() : state.NextStates(order.Status);
    }

    public async Task<DashboardSnapshot> GetDashboardAsync()
    {
        var count = await orders.CountTodayAsync();
        var revenue = await orders.RevenueTodayAsync();
        var low = await products.GetLowStockAsync(5);
        var latest = await orders.GetLatestAsync(8);
        var customers = await users.CountCustomersAsync();
        var productCount = await products.GetAllAsync(new ProductFilter());
        return new DashboardSnapshot(count, revenue, customers, productCount.Count, low, latest);
    }
}
