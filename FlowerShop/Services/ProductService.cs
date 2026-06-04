using FlowerShop.Models.Entities;
using FlowerShop.Patterns.Behavioral;
using FlowerShop.Patterns.Structural;
using FlowerShop.Repositories;

namespace FlowerShop.Services;

public interface IProductService
{
    Task<List<Product>> SearchAsync(ProductFilter filter);
    Task<Product?> GetAsync(int id);
    Task<List<Category>> CategoriesAsync();
    Task CreateAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
    Task<List<Product>> GetFeaturedAsync(int take = 4);
    Task<List<Product>> GetRecentAsync(int take = 6);
    IReadOnlyCollection<IProductSortStrategy> SortOptions { get; }
}

public class ProductService(IProductRepository products, ProductSortStrategyResolver sortResolver) : IProductService
{
    public async Task<List<Product>> SearchAsync(ProductFilter filter)
    {
        var items = await products.GetAllAsync(filter);
        var sorter = sortResolver.Resolve(filter.Sort);
        return sorter.Sort(items).ToList();
    }

    public Task<Product?> GetAsync(int id) => products.GetByIdAsync(id);
    public Task<List<Category>> CategoriesAsync() => products.GetCategoriesAsync();
    public Task CreateAsync(Product product) => products.AddAsync(product);
    public Task UpdateAsync(Product product) => products.UpdateAsync(product);
    public Task DeleteAsync(int id) => products.DeleteAsync(id);
    public Task<List<Product>> GetFeaturedAsync(int take = 4) => products.GetFeaturedAsync(take);
    public Task<List<Product>> GetRecentAsync(int take = 6) => products.GetRecentAsync(take);
    public IReadOnlyCollection<IProductSortStrategy> SortOptions => sortResolver.All;
}
