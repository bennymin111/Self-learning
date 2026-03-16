namespace Oms.Application.Services;

using Oms.Application.DTOs;
using Oms.Application.Mapping;
using Oms.Domain.Interfaces;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<CustomerDto?> GetCustomerAsync(Guid id, CancellationToken ct = default)
    {
        var customer = await _customerRepository.GetByIdAsync(id, ct).ConfigureAwait(false);
        return customer is null ? null : CustomerMapper.ToDto(customer);
    }

    public async Task<IReadOnlyList<CustomerDto>> GetAllCustomersAsync(CancellationToken ct = default)
    {
        var customers = await _customerRepository.GetAllAsync(ct).ConfigureAwait(false);
        return customers.Select(CustomerMapper.ToDto).ToList();
    }

    public async Task<CustomerDto> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken ct = default)
    {
        var customer = CustomerMapper.ToEntity(request);
        await _customerRepository.AddAsync(customer, ct).ConfigureAwait(false);
        return CustomerMapper.ToDto(customer);
    }
}
