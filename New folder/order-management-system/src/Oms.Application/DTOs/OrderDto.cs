namespace Oms.Application.DTOs;

public record OrderDto(
    Guid Id,
    Guid CustomerId,
    string CustomerName,
    List<OrderItemDto> Items,
    string Status,
    decimal TotalAmount,
    AddressDto ShippingAddress,
    DateTime CreatedAt,
    DateTime UpdatedAt);
