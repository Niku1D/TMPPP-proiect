using FlowerShop.Models.Entities;

namespace FlowerShop.Models.ViewModels;

public class ProductDetailsViewModel
{
    public Product Product { get; set; } = null!;
    public List<Review> Reviews { get; set; } = new();
    public List<Product> Related { get; set; } = new();
    public bool InWishlist { get; set; }
    public bool CanReview { get; set; }
}
