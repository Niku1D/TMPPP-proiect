using FlowerShop.Models.Entities;
using FlowerShop.Repositories;

namespace FlowerShop.Patterns.Behavioral;

public class ValidationContext
{
    public int UserId { get; init; }
    public List<CartItem> Items { get; init; } = new();
    public List<string> Errors { get; } = new();
    public bool IsValid => Errors.Count == 0;
}

public abstract class OrderValidationHandler
{
    private OrderValidationHandler? _next;

    public OrderValidationHandler LinkWith(OrderValidationHandler next)
    {
        _next = next;
        return next;
    }

    public async Task HandleAsync(ValidationContext ctx)
    {
        await ValidateAsync(ctx);
        if (ctx.IsValid && _next is not null)
            await _next.HandleAsync(ctx);
    }

    protected abstract Task ValidateAsync(ValidationContext ctx);
}

public class UserValidationHandler(IUserRepository users) : OrderValidationHandler
{
    protected override async Task ValidateAsync(ValidationContext ctx)
    {
        var user = await users.GetByIdAsync(ctx.UserId);
        if (user is null) ctx.Errors.Add("You must be signed in to place an order.");
    }
}

public class CartNotEmptyHandler : OrderValidationHandler
{
    protected override Task ValidateAsync(ValidationContext ctx)
    {
        if (ctx.Items.Count == 0) ctx.Errors.Add("Your cart is empty.");
        return Task.CompletedTask;
    }
}

public class StockValidationHandler(IProductRepository products) : OrderValidationHandler
{
    protected override async Task ValidateAsync(ValidationContext ctx)
    {
        foreach (var item in ctx.Items)
        {
            var p = await products.GetByIdAsync(item.ProductId);
            if (p is null)
                ctx.Errors.Add($"Product #{item.ProductId} no longer exists.");
            else if (p.Stock < item.Quantity)
                ctx.Errors.Add($"'{p.Name}' has only {p.Stock} in stock.");
        }
    }
}
