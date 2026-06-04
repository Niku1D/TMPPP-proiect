using System.ComponentModel.DataAnnotations;

namespace FlowerShop.Models.Entities;

public class Category
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Icon { get; set; } = "bi-flower3";

    public List<Product> Products { get; set; } = new();
}
