using FlowerShop.Data;
using FlowerShop.Models.Entities;
using FlowerShop.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Repositories;

public class ReviewRepository(AppDbContext db) : IReviewRepository
{
    public Task<List<Review>> GetForProductAsync(int productId) =>
        db.Reviews
            .Include(r => r.User)
            .Where(r => r.ProductId == productId && r.IsApproved)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    public Task<List<Review>> GetPendingAsync() =>
        db.Reviews
            .Include(r => r.User)
            .Include(r => r.Product)
            .Where(r => !r.IsApproved)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    public Task<Review?> GetByIdAsync(int id) => db.Reviews.FindAsync(id).AsTask();

    public async Task AddAsync(Review review)
    {
        db.Reviews.Add(review);
        await db.SaveChangesAsync();
    }

    public async Task SetApprovedAsync(int id, bool approved)
    {
        var r = await db.Reviews.FindAsync(id);
        if (r is null) return;
        r.IsApproved = approved;
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var r = await db.Reviews.FindAsync(id);
        if (r is null) return;
        db.Reviews.Remove(r);
        await db.SaveChangesAsync();
    }

    public Task<bool> UserPurchasedProductAsync(int userId, int productId) =>
        db.Orders
            .Where(o => o.UserId == userId && o.Status != OrderStatus.Cancelled)
            .SelectMany(o => o.Items)
            .AnyAsync(i => i.ProductId == productId);

    public Task<bool> UserAlreadyReviewedAsync(int userId, int productId) =>
        db.Reviews.AnyAsync(r => r.UserId == userId && r.ProductId == productId);
}
