using FlowerShop.Models.Entities;

namespace FlowerShop.Patterns.Structural.Composite;

/// <summary>
/// S5 — Composite Pattern: Leaf.
/// Represents a single flower product. Has no children.
/// </summary>
public class FlowerLeaf : IFlowerComponent
{
    public Product Product  { get; }
    public int     Quantity { get; }

    public FlowerLeaf(Product product, int quantity = 1)
    {
        Product  = product;
        Quantity = Math.Max(1, quantity);
    }

    public string  GetName()        => Quantity > 1 ? $"{Quantity}× {Product.Name}" : Product.Name;
    public decimal GetTotalPrice()  => Product.Price * Quantity;
    public string  GetDescription() => Product.Description;

    public bool IsLeaf => true;
    public IReadOnlyList<IFlowerComponent> Children => Array.Empty<IFlowerComponent>();

    public string Display(int depth = 0)
    {
        var indent = new string(' ', depth * 2);
        return $"{indent}🌸 {GetName()} — {GetTotalPrice():C}";
    }
}

