using FlowerShop.Models.Entities;
using FlowerShop.Repositories;

namespace FlowerShop.Patterns.Structural;

// S3 Decorator: wraps IProductRepository to add logging without changing the wrapped impl.
public class LoggingProductRepository : IProductRepository
{
    private readonly IProductRepository _inner;
    private readonly ILogger<LoggingProductRepository> _log;

    public LoggingProductRepository(IProductRepository inner, ILogger<LoggingProductRepository> log)
    {
        _inner = inner;
        _log = log;
    }

    public async Task<List<Product>> GetAllAsync(ProductFilter? filter = null)
    {
        _log.LogInformation("ProductRepository.GetAllAsync filter={@Filter}", filter);
        var result = await _inner.GetAllAsync(filter);
        _log.LogInformation("ProductRepository.GetAllAsync returned {Count} products", result.Count);
        return result;
    }

    public Task<Product?> GetByIdAsync(int id)
    {
        _log.LogInformation("ProductRepository.GetByIdAsync id={Id}", id);
        return _inner.GetByIdAsync(id);
    }

    public Task AddAsync(Product product)
    {
        _log.LogInformation("ProductRepository.AddAsync name={Name}", product.Name);
        return _inner.AddAsync(product);
    }

    public Task UpdateAsync(Product product)
    {
        _log.LogInformation("ProductRepository.UpdateAsync id={Id}", product.Id);
        return _inner.UpdateAsync(product);
    }

    public Task DeleteAsync(int id)
    {
        _log.LogInformation("ProductRepository.DeleteAsync id={Id}", id);
        return _inner.DeleteAsync(id);
    }

    public Task<List<Product>> GetLowStockAsync(int threshold)
    {
        _log.LogInformation("ProductRepository.GetLowStockAsync threshold={Threshold}", threshold);
        return _inner.GetLowStockAsync(threshold);
    }

    public Task<List<Category>> GetCategoriesAsync() => _inner.GetCategoriesAsync();

    public Task<List<Product>> GetFeaturedAsync(int take)
    {
        _log.LogInformation("ProductRepository.GetFeaturedAsync take={Take}", take);
        return _inner.GetFeaturedAsync(take);
    }

    public Task<List<Product>> GetRecentAsync(int take)
    {
        _log.LogInformation("ProductRepository.GetRecentAsync take={Take}", take);
        return _inner.GetRecentAsync(take);
    }
}
