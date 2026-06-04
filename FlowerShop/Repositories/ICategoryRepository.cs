using FlowerShop.Models.Entities;

namespace FlowerShop.Repositories;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task AddAsync(Category c);
    Task UpdateAsync(Category c);
    Task<bool> HasProductsAsync(int id);
    Task DeleteAsync(int id);
}
