using Oms.Domain.Entities;
using Oms.Domain.Enums;

namespace Oms.Domain.Tests.Builders;

public class OrderBuilder
{
    private Guid _id = Guid.NewGuid();
    private Guid _customerId = Guid.NewGuid();
    private List<OrderItem> _items = new();
    private OrderStatus _status = OrderStatus.Pending;
    private Address _address = new()
    {
        Street = "123 Main St",
        City = "Cape Town",
        Province = "Western Cape",
        PostalCode = "8001",
        Country = "South Africa"
    };

    public OrderBuilder WithId(Guid id) { _id = id; return this; }
    public OrderBuilder WithCustomerId(Guid id) { _customerId = id; return this; }
    public OrderBuilder WithItem(OrderItem item) { _items.Add(item); return this; }
    public OrderBuilder WithStatus(OrderStatus status) { _status = status; return this; }
    public OrderBuilder WithAddress(Address address) { _address = address; return this; }

    public Order Build()
    {
        var order = new Order
        {
            Id = _id,
            CustomerId = _customerId,
            Items = _items,
            Status = _status,
            ShippingAddress = _address,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            TotalAmount = _items.Sum(i => i.TotalPrice)
        };

        return order;
    }
}
