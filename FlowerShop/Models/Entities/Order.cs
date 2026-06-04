using System.ComponentModel.DataAnnotations.Schema;
using FlowerShop.Models.Enums;

namespace FlowerShop.Models.Entities;

public class Order
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [Column(TypeName = "numeric(10,2)")]
    public decimal Subtotal { get; set; }

    [Column(TypeName = "numeric(10,2)")]
    public decimal DiscountAmount { get; set; }

    [Column(TypeName = "numeric(10,2)")]
    public decimal TotalPrice { get; set; }

    public int? DiscountCodeId { get; set; }
    public DiscountCode? DiscountCode { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<OrderItem> Items { get; set; } = new();
}
