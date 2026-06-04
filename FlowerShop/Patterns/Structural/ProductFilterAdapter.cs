using Microsoft.AspNetCore.Http;

namespace FlowerShop.Patterns.Structural;

// S4 Adapter: turns raw HTTP query string into a strongly-typed ProductFilter.
public class ProductFilterAdapter
{
    public ProductFilter Adapt(IQueryCollection query)
    {
        var filter = new ProductFilter();

        if (int.TryParse(query["categoryId"], out var cat) && cat > 0)
            filter.CategoryId = cat;

        var color = query["color"].ToString();
        if (!string.IsNullOrWhiteSpace(color))
            filter.Color = color.Trim();

        if (decimal.TryParse(query["minPrice"], out var min) && min >= 0)
            filter.MinPrice = min;

        if (decimal.TryParse(query["maxPrice"], out var max) && max >= 0)
            filter.MaxPrice = max;

        var sort = query["sort"].ToString();
        if (!string.IsNullOrWhiteSpace(sort))
            filter.Sort = sort.Trim();

        var search = query["q"].ToString();
        if (!string.IsNullOrWhiteSpace(search))
            filter.Search = search.Trim();

        if (query["featured"].ToString() == "true") filter.OnlyFeatured = true;
        if (query["inStock"].ToString() == "true") filter.OnlyInStock = true;

        return filter;
    }
}
