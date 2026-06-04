using FlowerShop.Models.Entities;
using FlowerShop.Models.Enums;

namespace FlowerShop.Patterns.Creational;

public class OrderBuilder
{
    private int _userId;
    private readonly List<OrderItem> _items = new();
    private OrderStatus _status = OrderStatus.Pending;
    private DiscountCode? _discount;

    public OrderBuilder ForUser(int userId)
    {
        _userId = userId;
        return this;
    }

    public OrderBuilder WithItems(IEnumerable<CartItem> cartItems)
    {
        foreach (var ci in cartItems)
        {
            if (ci.Product is null) continue;
            _items.Add(new OrderItem
            {
                ProductId = ci.ProductId,
                Quantity = ci.Quantity,
                UnitPrice = ci.Product.Price
            });
        }
        return this;
    }

    public OrderBuilder WithStatus(OrderStatus status)
    {
        _status = status;
        return this;
    }

    public OrderBuilder WithDiscount(DiscountCode? discount)
    {
        _discount = discount;
        return this;
    }

    public Order Build()
    {
        if (_userId <= 0) throw new InvalidOperationException("Order requires a UserId");
        if (_items.Count == 0) throw new InvalidOperationException("Order requires at least one item");

        var subtotal = _items.Sum(i => i.UnitPrice * i.Quantity);
        var discount = 0m;
        if (_discount is not null && subtotal >= _discount.MinOrderTotal)
            discount = Math.Round(subtotal * _discount.Percentage / 100m, 2);

        var total = Math.Max(0m, subtotal - discount);

        return new Order
        {
            UserId = _userId,
            Status = _status,
            CreatedAt = DateTime.UtcNow,
            Subtotal = subtotal,
            DiscountAmount = discount,
            TotalPrice = total,
            DiscountCodeId = _discount?.Id,
            Items = _items
        };
    }
}
