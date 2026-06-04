using System.ComponentModel.DataAnnotations;

namespace FlowerShop.Models.ViewModels;

public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Icon { get; set; } = "bi-flower3";
}
