namespace Oms.Application.DTOs;

public record CreateCustomerRequest(
    string Name,
    string Email,
    string Street,
    string City,
    string Province,
    string PostalCode,
    string Country);
