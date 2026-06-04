using FlowerShop.Models.Entities;
using FlowerShop.Repositories;

namespace FlowerShop.Patterns.Behavioral;

public interface IOrderEventHandler
{
    Task HandleOrderPlacedAsync(Order order);
}

public class StockReducerHandler(IProductRepository products, ILogger<StockReducerHandler> log)
    : IOrderEventHandler
{
    public async Task HandleOrderPlacedAsync(Order order)
    {
        foreach (var item in order.Items)
        {
            var product = await products.GetByIdAsync(item.ProductId);
            if (product is null) continue;
            product.Stock = Math.Max(0, product.Stock - item.Quantity);
            await products.UpdateAsync(product);
            log.LogInformation("Reduced stock of product {Id} by {Qty}", product.Id, item.Quantity);
        }
    }
}

public class LowStockCheckerHandler(IProductRepository products, ILogger<LowStockCheckerHandler> log)
    : IOrderEventHandler
{
    public async Task HandleOrderPlacedAsync(Order order)
    {
        foreach (var item in order.Items)
        {
            var product = await products.GetByIdAsync(item.ProductId);
            if (product is not null && product.Stock < 5)
                log.LogWarning("LOW STOCK ALERT: Product {Name} (#{Id}) has {Stock} left", product.Name, product.Id,
                    product.Stock);
        }
    }
}
