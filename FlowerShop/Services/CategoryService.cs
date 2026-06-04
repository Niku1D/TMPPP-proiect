using FlowerShop.Models.Entities;
using FlowerShop.Repositories;

namespace FlowerShop.Services;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetAsync(int id);
    Task CreateAsync(Category c);
    Task UpdateAsync(Category c);
    Task<(bool ok, string? error)> DeleteAsync(int id);
}

public class CategoryService(ICategoryRepository repo) : ICategoryService
{
    public Task<List<Category>> GetAllAsync() => repo.GetAllAsync();
    public Task<Category?> GetAsync(int id) => repo.GetByIdAsync(id);
    public Task CreateAsync(Category c) => repo.AddAsync(c);
    public Task UpdateAsync(Category c) => repo.UpdateAsync(c);

    public async Task<(bool ok, string? error)> DeleteAsync(int id)
    {
        if (await repo.HasProductsAsync(id))
            return (false, "Cannot delete a category that still has products.");
        await repo.DeleteAsync(id);
        return (true, null);
    }
}
