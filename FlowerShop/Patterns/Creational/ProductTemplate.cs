using FlowerShop.Models.Entities;

namespace FlowerShop.Patterns.Creational;

public class ProductTemplate(Product source)
{
    public Product Source { get; } = source;

    public Product Clone()
    {
        return new Product
        {
            Id = 0,
            Name = Source.Name + " (Copy)",
            Description = Source.Description,
            Price = Source.Price,
            Stock = 0,
            Color = Source.Color,
            ImageUrl = Source.ImageUrl,
            CategoryId = Source.CategoryId
        };
    }
}
