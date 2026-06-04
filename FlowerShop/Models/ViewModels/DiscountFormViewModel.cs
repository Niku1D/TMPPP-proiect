using System.ComponentModel.DataAnnotations;

namespace FlowerShop.Models.ViewModels;

public class DiscountFormViewModel
{
    public int Id { get; set; }

    [Required, MaxLength(40)]
    public string Code { get; set; } = string.Empty;

    [Range(1, 100)]
    public int Percentage { get; set; }

    [Range(0, 100000)]
    public decimal MinOrderTotal { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public bool IsActive { get; set; } = true;

    [Range(0, int.MaxValue)]
    public int MaxUses { get; set; } = 0;
}
