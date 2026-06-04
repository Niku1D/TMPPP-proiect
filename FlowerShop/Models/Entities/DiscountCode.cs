using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlowerShop.Models.Entities;

public class DiscountCode
{
    public int Id { get; set; }

    [Required, MaxLength(40)]
    public string Code { get; set; } = string.Empty;

    [Range(1, 100)]
    public int Percentage { get; set; }

    [Column(TypeName = "numeric(10,2)")]
    public decimal MinOrderTotal { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public bool IsActive { get; set; } = true;

    public int UsageCount { get; set; }

    public int MaxUses { get; set; } = 0;
}
