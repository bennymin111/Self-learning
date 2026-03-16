namespace Oms.Application.DTOs;

public record CreateOrderRequest(
    Guid CustomerId,
    List<CreateOrderItemRequest> Items,
    AddressDto ShippingAddress);
