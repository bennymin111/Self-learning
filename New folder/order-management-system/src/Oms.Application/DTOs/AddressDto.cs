namespace Oms.Application.DTOs;

public record AddressDto(
    string Street,
    string City,
    string Province,
    string PostalCode,
    string Country);
