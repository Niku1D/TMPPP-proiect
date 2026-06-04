using FlowerShop.Models.Entities;
using FlowerShop.Repositories;

namespace FlowerShop.Services;

public interface IWishlistService
{
    Task<List<WishlistItem>> GetAsync(int userId);
    Task<int> CountAsync(int userId);
    Task<bool> ContainsAsync(int userId, int productId);
    Task<bool> ToggleAsync(int userId, int productId);
    Task RemoveAsync(int userId, int productId);
}

public class WishlistService(IWishlistRepository repo) : IWishlistService
{
    public Task<List<WishlistItem>> GetAsync(int userId) => repo.GetForUserAsync(userId);
    public Task<int> CountAsync(int userId) => repo.CountAsync(userId);
    public Task<bool> ContainsAsync(int userId, int productId) => repo.ContainsAsync(userId, productId);

    // returns true if added, false if removed
    public async Task<bool> ToggleAsync(int userId, int productId)
    {
        if (await repo.ContainsAsync(userId, productId))
        {
            await repo.RemoveAsync(userId, productId);
            return false;
        }
        await repo.AddAsync(userId, productId);
        return true;
    }

    public Task RemoveAsync(int userId, int productId) => repo.RemoveAsync(userId, productId);
}
