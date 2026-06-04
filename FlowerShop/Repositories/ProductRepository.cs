using FlowerShop.Data;
using FlowerShop.Models.Entities;
using FlowerShop.Patterns.Structural;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _db;

    public ProductRepository(AppDbContext db) => _db = db;

    public async Task<List<Product>> GetAllAsync(ProductFilter? filter = null)
    {
        var query = _db.Products
            .Include(p => p.Category)
            .Include(p => p.Reviews)
            .Where(p => p.IsActive)
            .AsQueryable();

        if (filter is not null)
        {
            if (filter.CategoryId is int catId)
                query = query.Where(p => p.CategoryId == catId);

            if (!string.IsNullOrWhiteSpace(filter.Color))
                query = query.Where(p => p.Color.ToLower() == filter.Color!.ToLower());

            if (filter.MinPrice is decimal min)
                query = query.Where(p => p.Price >= min);

            if (filter.MaxPrice is decimal max)
                query = query.Where(p => p.Price <= max);

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var q = filter.Search!.ToLower();
                query = query.Where(p =>
                    p.Name.ToLower().Contains(q) ||
                    p.Description.ToLower().Contains(q) ||
                    p.Color.ToLower().Contains(q));
            }

            if (filter.OnlyFeatured == true) query = query.Where(p => p.IsFeatured);
            if (filter.OnlyInStock == true) query = query.Where(p => p.Stock > 0);
        }

        return await query.ToListAsync();
    }

    public Task<Product?> GetByIdAsync(int id) =>
        _db.Products
            .Include(p => p.Category)
            .Include(p => p.Reviews).ThenInclude(r => r.User)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task AddAsync(Product product)
    {
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        _db.Products.Update(product);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var p = await _db.Products.FindAsync(id);
        if (p is not null)
        {
            // soft delete keeps order history intact
            p.IsActive = false;
            await _db.SaveChangesAsync();
        }
    }

    public Task<List<Product>> GetLowStockAsync(int threshold) =>
        _db.Products.Where(p => p.IsActive && p.Stock < threshold).ToListAsync();

    public Task<List<Category>> GetCategoriesAsync() => _db.Categories.ToListAsync();

    public Task<List<Product>> GetFeaturedAsync(int take) =>
        _db.Products
            .Include(p => p.Category)
            .Include(p => p.Reviews)
            .Where(p => p.IsActive && p.IsFeatured)
            .OrderByDescending(p => p.CreatedAt)
            .Take(take)
            .ToListAsync();

    public Task<List<Product>> GetRecentAsync(int take) =>
        _db.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.CreatedAt)
            .Take(take)
            .ToListAsync();
}
