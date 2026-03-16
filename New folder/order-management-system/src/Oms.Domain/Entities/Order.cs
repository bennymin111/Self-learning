namespace Oms.Domain.Entities;

public class Order
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public List<OrderItem> Items { get; set; } = [];
    public Enums.OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public Address ShippingAddress { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
