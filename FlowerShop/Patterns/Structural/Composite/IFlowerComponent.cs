namespace FlowerShop.Patterns.Structural.Composite;


public interface IFlowerComponent
{
    string  GetName();
    decimal GetTotalPrice();
    string  GetDescription();


    bool IsLeaf { get; }


    IReadOnlyList<IFlowerComponent> Children { get; }
    
    string Display(int depth = 0);
}

