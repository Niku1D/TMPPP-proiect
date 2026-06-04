using System.Text.Json;
using FlowerShop.Models.Entities;

namespace FlowerShop.Patterns.Creational;

public class CartSessionService(IHttpContextAccessor http)
{
    private const string SessionKey = "cart";
    private List<CartLine>? _lines;

    private List<CartLine> Load()
    {
        if (_lines is not null) return _lines;

        var session = http.HttpContext?.Session;
        var json = session?.GetString(SessionKey);
        _lines = string.IsNullOrEmpty(json)
            ? []
            : JsonSerializer.Deserialize<List<CartLine>>(json) ?? new List<CartLine>();
        return _lines;
    }

    private void Save()
    {
        var session = http.HttpContext?.Session;
        session?.SetString(SessionKey, JsonSerializer.Serialize(_lines ?? new List<CartLine>()));
    }

    public IReadOnlyList<CartLine> Lines => Load();

    public int ItemCount => Load().Sum(l => l.Quantity);

    public void Add(int productId, int quantity)
    {
        var lines = Load();
        var existing = lines.FirstOrDefault(l => l.ProductId == productId);
        if (existing is null)
            lines.Add(new CartLine { ProductId = productId, Quantity = quantity });
        else
            existing.Quantity += quantity;
        Save();
    }

    public void UpdateQuantity(int productId, int quantity)
    {
        var lines = Load();
        var existing = lines.FirstOrDefault(l => l.ProductId == productId);
        if (existing is null) return;
        if (quantity <= 0) lines.Remove(existing);
        else existing.Quantity = quantity;
        Save();
    }

    public void Remove(int productId)
    {
        var lines = Load();
        lines.RemoveAll(l => l.ProductId == productId);
        Save();
    }

    public void Clear()
    {
        _lines = new List<CartLine>();
        Save();
    }
}

public class CartLine
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
