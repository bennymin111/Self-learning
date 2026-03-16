namespace Oms.Application.DTOs;

public record CustomerDto(
    Guid Id,
    string Name,
    string Email,
    AddressDto ShippingAddress,
    DateTime CreatedAt);
