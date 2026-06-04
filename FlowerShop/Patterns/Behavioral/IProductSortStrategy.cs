using FlowerShop.Models.Entities;

namespace FlowerShop.Patterns.Behavioral;

public interface IProductSortStrategy
{
    string Key { get; }
    string Label { get; }
    IEnumerable<Product> Sort(IEnumerable<Product> products);
}

public class SortByPriceAsc : IProductSortStrategy
{
    public string Key => "price_asc";
    public string Label => "Price (low to high)";
    public IEnumerable<Product> Sort(IEnumerable<Product> products) => products.OrderBy(p => p.Price);
}

public class SortByPriceDesc : IProductSortStrategy
{
    public string Key => "price_desc";
    public string Label => "Price (high to low)";
    public IEnumerable<Product> Sort(IEnumerable<Product> products) => products.OrderByDescending(p => p.Price);
}

public class SortByName : IProductSortStrategy
{
    public string Key => "name";
    public string Label => "Name (A–Z)";
    public IEnumerable<Product> Sort(IEnumerable<Product> products) => products.OrderBy(p => p.Name);
}

public class SortByNewest : IProductSortStrategy
{
    public string Key => "newest";
    public string Label => "Newest arrivals";
    public IEnumerable<Product> Sort(IEnumerable<Product> products) => products.OrderByDescending(p => p.CreatedAt);
}

public class SortByRating : IProductSortStrategy
{
    public string Key => "rating";
    public string Label => "Top rated";
    public IEnumerable<Product> Sort(IEnumerable<Product> products) =>
        products.OrderByDescending(p => p.AverageRating).ThenByDescending(p => p.ReviewCount);
}

public class ProductSortStrategyResolver
{
    private readonly Dictionary<string, IProductSortStrategy> _strategies;
    public IReadOnlyCollection<IProductSortStrategy> All => _strategies.Values;

    public ProductSortStrategyResolver(IEnumerable<IProductSortStrategy> strategies)
    {
        _strategies = strategies.ToDictionary(s => s.Key, s => s);
    }

    public IProductSortStrategy Resolve(string? key) =>
        key is not null && _strategies.TryGetValue(key, out var s) ? s : _strategies["name"];
}
