using FlowerShop.Models.Entities;
using FlowerShop.Repositories;

namespace FlowerShop.Services;

public interface IDiscountService
{
    Task<(DiscountCode? code, string? error)> ValidateAsync(string? code, decimal subtotal);
    Task<List<DiscountCode>> GetAllAsync();
    Task<DiscountCode?> GetByIdAsync(int id);
    Task CreateAsync(DiscountCode code);
    Task UpdateAsync(DiscountCode code);
    Task DeleteAsync(int id);
}

public class DiscountService(IDiscountCodeRepository repo) : IDiscountService
{
    public async Task<(DiscountCode? code, string? error)> ValidateAsync(string? code, decimal subtotal)
    {
        if (string.IsNullOrWhiteSpace(code)) return (null, null);
        var c = await repo.GetByCodeAsync(code.Trim());
        if (c is null) return (null, "Code not recognised.");
        if (!c.IsActive) return (null, "Code is no longer active.");
        if (c.ExpiresAt is DateTime exp && exp < DateTime.UtcNow) return (null, "Code has expired.");
        if (c.MaxUses > 0 && c.UsageCount >= c.MaxUses) return (null, "Code has been fully redeemed.");
        if (subtotal < c.MinOrderTotal) return (null, $"Code requires a minimum order of ${c.MinOrderTotal:0.00}.");
        return (c, null);
    }

    public Task<List<DiscountCode>> GetAllAsync() => repo.GetAllAsync();
    public Task<DiscountCode?> GetByIdAsync(int id) => repo.GetByIdAsync(id);
    public Task CreateAsync(DiscountCode code) => repo.AddAsync(code);
    public Task UpdateAsync(DiscountCode code) => repo.UpdateAsync(code);
    public Task DeleteAsync(int id) => repo.DeleteAsync(id);
}
