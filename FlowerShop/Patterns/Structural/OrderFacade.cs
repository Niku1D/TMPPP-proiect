using FlowerShop.Models.Entities;
using FlowerShop.Models.Enums;
using FlowerShop.Patterns.Behavioral;
using FlowerShop.Patterns.Creational;
using FlowerShop.Repositories;
using FlowerShop.Services;

namespace FlowerShop.Patterns.Structural;

// S2 Facade: hides the complexity of placing/cancelling an order.
// PlaceOrder orchestrates: discount validation → validation chain → builder → persist → notify observers → clear cart.
public class OrderFacade(
    IProductRepository products,
    IOrderRepository orders,
    IUserRepository users,
    IDiscountCodeRepository discounts,
    IDiscountService discountService,
    CartSessionService cart,
    IEnumerable<IOrderEventHandler> eventHandlers)
{
    public async Task<OrderResult> PlaceOrderAsync(int userId, string? discountCode)
    {
        var cartItems = new List<CartItem>();
        foreach (var line in cart.Lines)
        {
            var p = await products.GetByIdAsync(line.ProductId);
            if (p is null) continue;
            cartItems.Add(new CartItem { ProductId = p.Id, Quantity = line.Quantity, Product = p });
        }

        var ctx = new ValidationContext { UserId = userId, Items = cartItems };
        var userHandler = new UserValidationHandler(users);
        var cartHandler = new CartNotEmptyHandler();
        var stockHandler = new StockValidationHandler(products);
        userHandler.LinkWith(cartHandler).LinkWith(stockHandler);

        await userHandler.HandleAsync(ctx);
        if (!ctx.IsValid) return OrderResult.Failure(ctx.Errors);

        var subtotal = cartItems.Sum(i => (i.Product?.Price ?? 0m) * i.Quantity);
        var (discount, discountError) = await discountService.ValidateAsync(discountCode, subtotal);
        if (!string.IsNullOrEmpty(discountError))
            return OrderResult.Failure(new List<string> { discountError });

        var order = new OrderBuilder()
            .ForUser(userId)
            .WithItems(cartItems)
            .WithDiscount(discount)
            .Build();

        await orders.AddAsync(order);

        if (discount is not null)
            await discounts.IncrementUsageAsync(discount.Id);

        foreach (var h in eventHandlers)
            await h.HandleOrderPlacedAsync(order);

        cart.Clear();
        return OrderResult.Success(order);
    }

    public async Task<(bool ok, string? error)> CancelByCustomerAsync(int userId, int orderId)
    {
        var order = await orders.GetByIdAsync(orderId);
        if (order is null || order.UserId != userId) return (false, "Order not found.");
        if (order.Status != OrderStatus.Pending)
            return (false, "Only Pending orders can be cancelled by the customer.");

        order.Status = OrderStatus.Cancelled;
        await orders.UpdateAsync(order);

        // restock items
        foreach (var item in order.Items)
        {
            var p = await products.GetByIdAsync(item.ProductId);
            if (p is null) continue;
            p.Stock += item.Quantity;
            await products.UpdateAsync(p);
        }
        return (true, null);
    }
}

public class OrderResult
{
    public bool Ok { get; private init; }
    public Order? Order { get; private init; }
    public List<string> Errors { get; private init; } = new();

    public static OrderResult Success(Order order) => new() { Ok = true, Order = order };
    public static OrderResult Failure(List<string> errors) => new() { Ok = false, Errors = errors };
}
