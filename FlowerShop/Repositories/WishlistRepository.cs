using FlowerShop.Data;
using FlowerShop.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Repositories;

public class WishlistRepository(AppDbContext db) : IWishlistRepository
{
    public Task<List<WishlistItem>> GetForUserAsync(int userId) =>
        db.WishlistItems
            .Include(w => w.Product).ThenInclude(p => p!.Category)
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.AddedAt)
            .ToListAsync();

    public Task<bool> ContainsAsync(int userId, int productId) =>
        db.WishlistItems.AnyAsync(w => w.UserId == userId && w.ProductId == productId);

    public async Task AddAsync(int userId, int productId)
    {
        if (await ContainsAsync(userId, productId)) return;
        db.WishlistItems.Add(new WishlistItem { UserId = userId, ProductId = productId, AddedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();
    }

    public async Task RemoveAsync(int userId, int productId)
    {
        var item = await db.WishlistItems
            .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);
        if (item is null) return;
        db.WishlistItems.Remove(item);
        await db.SaveChangesAsync();
    }

    public Task<int> CountAsync(int userId) =>
        db.WishlistItems.CountAsync(w => w.UserId == userId);
}
