namespace FlowerShop.Patterns.Structural;

public class ProductFilter
{
    public int? CategoryId { get; set; }
    public string? Color { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? Sort { get; set; }
    public string? Search { get; set; }
    public bool? OnlyFeatured { get; set; }
    public bool? OnlyInStock { get; set; }
}
