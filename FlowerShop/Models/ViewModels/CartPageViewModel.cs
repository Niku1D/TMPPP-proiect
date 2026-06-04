using FlowerShop.Services;

namespace FlowerShop.Models.ViewModels;

public class CartPageViewModel
{
    public List<CartViewLine> Lines { get; set; } = new();
    public decimal Subtotal { get; set; }
    public string? DiscountCode { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal Total => Math.Max(0m, Subtotal - DiscountAmount);
    public string? DiscountError { get; set; }
}
