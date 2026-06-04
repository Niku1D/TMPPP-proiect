namespace FlowerShop.Patterns.Structural.Composite;

/// <summary>
/// S5 — Composite Pattern: Component.
/// Both individual flowers (FlowerLeaf) and bundles (FlowerBundle) implement this interface,
/// allowing clients to treat them uniformly.
/// </summary>
public interface IFlowerComponent
{
    string  GetName();
    decimal GetTotalPrice();
    string  GetDescription();

    /// <summary>True for leaf nodes (single product), false for composites (bundles).</summary>
    bool IsLeaf { get; }

    /// <summary>Child components — empty for leaves, populated for bundles.</summary>
    IReadOnlyList<IFlowerComponent> Children { get; }

    /// <summary>Produces an indented text representation of the tree.</summary>
    string Display(int depth = 0);
}

