namespace FlowerShop.Patterns.Structural.Composite;


public class FlowerBundle : IFlowerComponent
{
    private readonly List<IFlowerComponent> _children = new();

    public string  Name        { get; }
    public string  Description { get; }

 
    public decimal Markup { get; init; } = 1.0m;

    public FlowerBundle(string name, string description = "", decimal markup = 1.0m)
    {
        Name        = name;
        Description = description;
        Markup      = markup;
    }


    public void Add(IFlowerComponent component)
    {
        ArgumentNullException.ThrowIfNull(component);
        _children.Add(component);
    }

    public void Remove(IFlowerComponent component) => _children.Remove(component);



    public string GetName() => Name;

    public decimal GetTotalPrice() =>
        Math.Round(_children.Sum(c => c.GetTotalPrice()) * Markup, 2);

    public string GetDescription() =>
        string.IsNullOrWhiteSpace(Description)
            ? string.Join(", ", _children.Select(c => c.GetName()))
            : Description;

    public bool IsLeaf => false;
    public IReadOnlyList<IFlowerComponent> Children => _children.AsReadOnly();

    public string Display(int depth = 0)
    {
        var indent = new string(' ', depth * 2);
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"{indent}💐 {Name} — {GetTotalPrice():C}");
        foreach (var child in _children)
            sb.AppendLine(child.Display(depth + 1));
        return sb.ToString().TrimEnd();
    }
}

