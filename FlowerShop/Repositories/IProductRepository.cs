using FlowerShop.Models.Entities;
using FlowerShop.Patterns.Structural;

namespace FlowerShop.Repositories;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync(ProductFilter? filter = null);
    Task<Product?> GetByIdAsync(int id);
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
    Task<List<Product>> GetLowStockAsync(int threshold);
    Task<List<Category>> GetCategoriesAsync();
    Task<List<Product>> GetFeaturedAsync(int take);
    Task<List<Product>> GetRecentAsync(int take);
}
