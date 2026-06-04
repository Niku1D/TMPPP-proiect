using FlowerShop.Models.Entities;
using FlowerShop.Patterns.Creational;
using FlowerShop.Repositories;

namespace FlowerShop.Services;

public interface ICartService
{
    Task<List<CartViewLine>> GetLinesAsync();
    Task<decimal> GetTotalAsync();
    int ItemCount { get; }
    Task AddAsync(int productId, int quantity);
    void UpdateQuantity(int productId, int quantity);
    void Remove(int productId);
    void Clear();
}

public record CartViewLine(Product Product, int Quantity, decimal Subtotal);

public class CartService : ICartService
{
    private readonly CartSessionService _session;
    private readonly IProductRepository _products;

    public CartService(CartSessionService session, IProductRepository products)
    {
        _session = session;
        _products = products;
    }

    public int ItemCount => _session.ItemCount;

    public async Task<List<CartViewLine>> GetLinesAsync()
    {
        var result = new List<CartViewLine>();
        foreach (var line in _session.Lines)
        {
            var product = await _products.GetByIdAsync(line.ProductId);
            if (product is null) continue;
            result.Add(new CartViewLine(product, line.Quantity, product.Price * line.Quantity));
        }
        return result;
    }

    public async Task<decimal> GetTotalAsync()
    {
        var lines = await GetLinesAsync();
        return lines.Sum(l => l.Subtotal);
    }

    public Task AddAsync(int productId, int quantity)
    {
        _session.Add(productId, Math.Max(1, quantity));
        return Task.CompletedTask;
    }

    public void UpdateQuantity(int productId, int quantity) => _session.UpdateQuantity(productId, quantity);
    public void Remove(int productId) => _session.Remove(productId);
    public void Clear() => _session.Clear();
}
