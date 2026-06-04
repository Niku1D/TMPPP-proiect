using System.ComponentModel.DataAnnotations;
using FlowerShop.Models.Entities;

namespace FlowerShop.Models.ViewModels;

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 100000)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    [Required, MaxLength(50)]
    public string Color { get; set; } = string.Empty;

    [MaxLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    [Required]
    public int CategoryId { get; set; }

    [MaxLength(40)]
    public string Sku { get; set; } = string.Empty;

    public bool IsFeatured { get; set; }

    public List<Category> Categories { get; set; } = new();
}
