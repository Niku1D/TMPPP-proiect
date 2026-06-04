using FlowerShop.Models.Entities;
using FlowerShop.Repositories;

namespace FlowerShop.Services;

public interface IReviewService
{
    Task<List<Review>> GetForProductAsync(int productId);
    Task<List<Review>> GetPendingAsync();
    Task<(bool ok, string? error)> SubmitAsync(int userId, int productId, int rating, string comment);
    Task ApproveAsync(int id);
    Task DeleteAsync(int id);
    Task<bool> UserCanReviewAsync(int userId, int productId);
}

public class ReviewService(IReviewRepository reviews) : IReviewService
{
    public Task<List<Review>> GetForProductAsync(int productId) => reviews.GetForProductAsync(productId);
    public Task<List<Review>> GetPendingAsync() => reviews.GetPendingAsync();

    public async Task<(bool ok, string? error)> SubmitAsync(int userId, int productId, int rating, string comment)
    {
        if (rating < 1 || rating > 5) return (false, "Rating must be between 1 and 5.");
        if (string.IsNullOrWhiteSpace(comment)) return (false, "Please write a short comment.");

        if (!await reviews.UserPurchasedProductAsync(userId, productId))
            return (false, "You can only review products you've purchased.");

        if (await reviews.UserAlreadyReviewedAsync(userId, productId))
            return (false, "You've already reviewed this product.");

        await reviews.AddAsync(new Review
        {
            UserId = userId,
            ProductId = productId,
            Rating = rating,
            Comment = comment.Trim(),
            IsApproved = true,
            CreatedAt = DateTime.UtcNow
        });
        return (true, null);
    }

    public Task ApproveAsync(int id) => reviews.SetApprovedAsync(id, true);
    public Task DeleteAsync(int id) => reviews.DeleteAsync(id);

    public async Task<bool> UserCanReviewAsync(int userId, int productId)
    {
        if (!await reviews.UserPurchasedProductAsync(userId, productId)) return false;
        return !(await reviews.UserAlreadyReviewedAsync(userId, productId));
    }
}
