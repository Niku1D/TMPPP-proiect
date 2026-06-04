using FlowerShop.Models.Entities;

namespace FlowerShop.Repositories;

public interface IReviewRepository
{
    Task<List<Review>> GetForProductAsync(int productId);
    Task<List<Review>> GetPendingAsync();
    Task<Review?> GetByIdAsync(int id);
    Task AddAsync(Review review);
    Task SetApprovedAsync(int id, bool approved);
    Task DeleteAsync(int id);
    Task<bool> UserPurchasedProductAsync(int userId, int productId);
    Task<bool> UserAlreadyReviewedAsync(int userId, int productId);
}
