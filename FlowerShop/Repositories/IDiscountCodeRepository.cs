using FlowerShop.Models.Entities;

namespace FlowerShop.Repositories;

public interface IDiscountCodeRepository
{
    Task<DiscountCode?> GetByCodeAsync(string code);
    Task<DiscountCode?> GetByIdAsync(int id);
    Task<List<DiscountCode>> GetAllAsync();
    Task AddAsync(DiscountCode code);
    Task UpdateAsync(DiscountCode code);
    Task DeleteAsync(int id);
    Task IncrementUsageAsync(int id);
}
