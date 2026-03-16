namespace Oms.Application.Services;

using Oms.Application.DTOs;

public interface ICustomerService
{
    Task<CustomerDto?> GetCustomerAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<CustomerDto>> GetAllCustomersAsync(CancellationToken ct = default);
    Task<CustomerDto> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken ct = default);
}
