namespace Oms.Application.Mapping;

using Oms.Application.DTOs;
using Oms.Domain.Entities;

public static class OrderMapper
{
    public static OrderDto ToDto(Order order, Customer? customer) =>
        new(
            Id: order.Id,
            CustomerId: order.CustomerId,
            CustomerName: customer?.Name ?? "Unknown",
            Items: order.Items.Select(ToDto).ToList(),
            Status: order.Status.ToString(),
            TotalAmount: order.TotalAmount,
            ShippingAddress: AddressToDto(order.ShippingAddress),
            CreatedAt: order.CreatedAt,
            UpdatedAt: order.UpdatedAt);

    public static OrderItemDto ToDto(OrderItem item) =>
        new(
            ProductId: item.ProductId,
            ProductName: item.ProductName,
            Quantity: item.Quantity,
            UnitPrice: item.UnitPrice,
            TotalPrice: item.TotalPrice);

    public static Order ToEntity(CreateOrderRequest request) =>
        new()
        {
            Id = Guid.NewGuid(),
            CustomerId = request.CustomerId,
            Items = request.Items.Select(ToEntity).ToList(),
            Status = Domain.Enums.OrderStatus.Pending,
            ShippingAddress = AddressToEntity(request.ShippingAddress),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

    public static OrderItem ToEntity(CreateOrderItemRequest request) =>
        new()
        {
            ProductId = request.ProductId,
            Quantity = request.Quantity
        };

    private static AddressDto AddressToDto(Address address) =>
        new(
            Street: address.Street,
            City: address.City,
            Province: address.Province,
            PostalCode: address.PostalCode,
            Country: address.Country);

    private static Address AddressToEntity(AddressDto dto) =>
        new()
        {
            Street = dto.Street,
            City = dto.City,
            Province = dto.Province,
            PostalCode = dto.PostalCode,
            Country = dto.Country
        };
}
