namespace Oms.Application.Mapping;

using Oms.Application.DTOs;
using Oms.Domain.Entities;

public static class CustomerMapper
{
    public static CustomerDto ToDto(Customer customer) =>
        new(
            Id: customer.Id,
            Name: customer.Name,
            Email: customer.Email,
            ShippingAddress: new AddressDto(
                Street: customer.ShippingAddress.Street,
                City: customer.ShippingAddress.City,
                Province: customer.ShippingAddress.Province,
                PostalCode: customer.ShippingAddress.PostalCode,
                Country: customer.ShippingAddress.Country),
            CreatedAt: customer.CreatedAt);

    public static Customer ToEntity(CreateCustomerRequest request) =>
        new()
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            ShippingAddress = new Address
            {
                Street = request.Street,
                City = request.City,
                Province = request.Province,
                PostalCode = request.PostalCode,
                Country = request.Country
            },
            CreatedAt = DateTime.UtcNow
        };
}
