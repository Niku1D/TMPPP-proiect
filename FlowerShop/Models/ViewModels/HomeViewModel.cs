using FlowerShop.Models.Entities;

namespace FlowerShop.Models.ViewModels;

public class HomeViewModel
{
    public List<Product> Featured { get; set; } = new();
    public List<Product> Recent { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
}
