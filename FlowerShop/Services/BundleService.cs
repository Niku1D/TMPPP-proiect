using FlowerShop.Patterns.Structural.Composite;
using FlowerShop.Repositories;

namespace FlowerShop.Services;

public interface IBundleService
{
    Task<FlowerBundle?> BuildAsync(string bundleName, string description, decimal markup,
        IEnumerable<(int ProductId, int Quantity)> items);

    Task<List<FlowerBundle>> GetFeaturedBundlesAsync();
}

public class BundleService(IProductRepository products) : IBundleService
{
    public async Task<FlowerBundle?> BuildAsync(
        string bundleName, string description, decimal markup,
        IEnumerable<(int ProductId, int Quantity)> items)
    {
        var bundle = new FlowerBundle(bundleName, description, markup);

        foreach (var (productId, qty) in items)
        {
            var product = await products.GetByIdAsync(productId);
            if (product is null) continue;
            bundle.Add(new FlowerLeaf(product, qty));
        }

        return bundle.Children.Count == 0 ? null : bundle;
    }

    public async Task<List<FlowerBundle>> GetFeaturedBundlesAsync()
    {
        // Grab the first 8 active products from the repository and create 2 sample bundles.
        var all = await products.GetAllAsync();
        var active = all.Where(p => p.IsActive && p.Stock > 0).Take(8).ToList();

        var result = new List<FlowerBundle>();

        if (active.Count >= 3)
        {
            // Bundle 1: Spring Bouquet (3 flowers, 5% markup for packaging)
            var spring = new FlowerBundle("Spring Bouquet",
                "A cheerful mix of seasonal flowers — perfect for any occasion.", markup: 1.05m);
            spring.Add(new FlowerLeaf(active[0], 3));
            spring.Add(new FlowerLeaf(active[1], 2));
            spring.Add(new FlowerLeaf(active[2], 1));
            result.Add(spring);
        }

        if (active.Count >= 6)
        {
            // Bundle 2: Romantic Gift Set (nested composite — a sub-bouquet inside a larger bundle)
            var subBouquet = new FlowerBundle("Rose Sub-Bouquet",
                "Classic roses arrangement.", markup: 1.0m);
            subBouquet.Add(new FlowerLeaf(active[3], 5));
            subBouquet.Add(new FlowerLeaf(active[4], 3));

            var romantic = new FlowerBundle("Romantic Gift Set",
                "A luxurious set featuring a rose bouquet plus accent flowers.", markup: 1.10m);
            romantic.Add(subBouquet);            // ← nested Composite!
            romantic.Add(new FlowerLeaf(active[5], 2));
            result.Add(romantic);
        }

        return result;
    }
}

