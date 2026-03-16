using Oms.Domain.Entities;
using Oms.Domain.Interfaces;

namespace Oms.Application.Tests.Stubs;

// Stubs return predetermined data regardless of input — used to control indirect inputs.
// No matter what ID you pass, the stub always returns the same hardcoded order.
public class StubOrderRepository : IOrderRepository
{
    private readonly Order? _orderToReturn;

    public StubOrderRepository(Order? orderToReturn = null)
    {
        _orderToReturn = orderToReturn;
    }

    public Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_orderToReturn);
    }

    public Task<IReadOnlyList<Order>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Order> result = _orderToReturn is not null
            ? new List<Order> { _orderToReturn }.AsReadOnly()
            : new List<Order>().AsReadOnly();
        return Task.FromResult(result);
    }

    public Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Order> result = _orderToReturn is not null
            ? new List<Order> { _orderToReturn }.AsReadOnly()
            : new List<Order>().AsReadOnly();
        return Task.FromResult(result);
    }

    public Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
