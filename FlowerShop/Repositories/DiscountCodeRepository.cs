using FlowerShop.Data;
using FlowerShop.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Repositories;

public class DiscountCodeRepository(AppDbContext db) : IDiscountCodeRepository
{
    public Task<DiscountCode?> GetByCodeAsync(string code) =>
        db.DiscountCodes.FirstOrDefaultAsync(c => c.Code.ToUpper() == code.ToUpper());

    public Task<DiscountCode?> GetByIdAsync(int id) => db.DiscountCodes.FindAsync(id).AsTask();

    public Task<List<DiscountCode>> GetAllAsync() =>
        db.DiscountCodes.OrderByDescending(c => c.IsActive).ThenBy(c => c.Code).ToListAsync();

    public async Task AddAsync(DiscountCode code)
    {
        db.DiscountCodes.Add(code);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(DiscountCode code)
    {
        db.DiscountCodes.Update(code);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var c = await db.DiscountCodes.FindAsync(id);
        if (c is null) return;
        db.DiscountCodes.Remove(c);
        await db.SaveChangesAsync();
    }

    public async Task IncrementUsageAsync(int id)
    {
        var c = await db.DiscountCodes.FindAsync(id);
        if (c is null) return;
        c.UsageCount++;
        await db.SaveChangesAsync();
    }
}
