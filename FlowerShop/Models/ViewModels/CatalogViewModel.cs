using FlowerShop.Models.Entities;
using FlowerShop.Patterns.Behavioral;
using FlowerShop.Patterns.Structural;

namespace FlowerShop.Models.ViewModels;

public class CatalogViewModel
{
    public List<Product> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public ProductFilter Filter { get; set; } = new();
    public IReadOnlyCollection<IProductSortStrategy> SortOptions { get; set; } = Array.Empty<IProductSortStrategy>();
}
