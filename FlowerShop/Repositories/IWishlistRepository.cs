using FlowerShop.Models.Entities;

namespace FlowerShop.Repositories;

public interface IWishlistRepository
{
    Task<List<WishlistItem>> GetForUserAsync(int userId);
    Task<bool> ContainsAsync(int userId, int productId);
    Task AddAsync(int userId, int productId);
    Task RemoveAsync(int userId, int productId);
    Task<int> CountAsync(int userId);
}
