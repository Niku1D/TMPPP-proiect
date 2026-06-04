using FlowerShop.Data;
using FlowerShop.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Repositories;

public class CategoryRepository(AppDbContext db) : ICategoryRepository
{
    public Task<List<Category>> GetAllAsync() =>
        db.Categories.OrderBy(c => c.Name).ToListAsync();

    public Task<Category?> GetByIdAsync(int id) => db.Categories.FindAsync(id).AsTask();

    public async Task AddAsync(Category c)
    {
        db.Categories.Add(c);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category c)
    {
        db.Categories.Update(c);
        await db.SaveChangesAsync();
    }

    public Task<bool> HasProductsAsync(int id) =>
        db.Products.AnyAsync(p => p.CategoryId == id);

    public async Task DeleteAsync(int id)
    {
        var c = await db.Categories.FindAsync(id);
        if (c is null) return;
        db.Categories.Remove(c);
        await db.SaveChangesAsync();
    }
}
