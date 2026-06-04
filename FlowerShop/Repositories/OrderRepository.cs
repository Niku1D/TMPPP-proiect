using FlowerShop.Data;
using FlowerShop.Models.Entities;
using FlowerShop.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Repositories;

public class OrderRepository(AppDbContext db) : IOrderRepository
{
    public Task<Order?> GetByIdAsync(int id) =>
        db.Orders
            .Include(o => o.User)
            .Include(o => o.DiscountCode)
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

    public Task<List<Order>> GetByUserAsync(int userId) =>
        db.Orders
            .Where(o => o.UserId == userId)
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

    public Task<List<Order>> GetAllAsync(OrderStatus? statusFilter = null)
    {
        var q = db.Orders.Include(o => o.User).AsQueryable();
        if (statusFilter is OrderStatus s)
            q = q.Where(o => o.Status == s);
        return q.OrderByDescending(o => o.CreatedAt).ToListAsync();
    }

    public async Task AddAsync(Order order)
    {
        db.Orders.Add(order);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Order order)
    {
        db.Orders.Update(order);
        await db.SaveChangesAsync();
    }

    public Task<int> CountTodayAsync()
    {
        var today = DateTime.UtcNow.Date;
        return db.Orders.CountAsync(o => o.CreatedAt >= today);
    }

    public async Task<decimal> RevenueTodayAsync()
    {
        var today = DateTime.UtcNow.Date;
        return await db.Orders
            .Where(o => o.CreatedAt >= today && o.Status != OrderStatus.Cancelled)
            .SumAsync(o => (decimal?)o.TotalPrice) ?? 0m;
    }

    public Task<List<Order>> GetLatestAsync(int count) =>
        db.Orders
            .Include(o => o.User)
            .OrderByDescending(o => o.CreatedAt)
            .Take(count)
            .ToListAsync();
}
