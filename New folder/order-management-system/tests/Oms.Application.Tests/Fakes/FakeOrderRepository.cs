using Oms.Domain.Entities;
using Oms.Domain.Interfaces;

namespace Oms.Application.Tests.Fakes;

// Fakes have working implementations but take shortcuts — an in-memory dictionary
// instead of a real database. Data is actually stored and retrieved, enabling
// integration-style tests without external dependencies.
public class FakeOrderRepository : IOrderRepository
{
    private readonly Dictionary<Guid, Order> _store = new();

    public IReadOnlyDictionary<Guid, Order> Store => _store;

    public Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _store.TryGetValue(id, out var order);
        return Task.FromResult(order);
    }

    public Task<IReadOnlyList<Order>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Order> result = _store.Values
            .Where(o => o.CustomerId == customerId)
            .ToList()
            .AsReadOnly();
        return Task.FromResult(result);
    }

    public Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Order> result = _store.Values.ToList().AsReadOnly();
        return Task.FromResult(result);
    }

    public Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        _store[order.Id] = order;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        _store[order.Id] = order;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _store.Remove(id);
        return Task.CompletedTask;
    }
}
