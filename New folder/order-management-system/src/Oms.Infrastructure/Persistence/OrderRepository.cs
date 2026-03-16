using MongoDB.Driver;
using Oms.Domain.Entities;
using Oms.Domain.Interfaces;

namespace Oms.Infrastructure.Persistence;

public sealed class OrderRepository : IOrderRepository
{
    private readonly IMongoCollection<Order> _collection;

    public OrderRepository(MongoDbContext context)
    {
        _collection = context.Orders;
    }

    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Order>.Filter.Eq("_id", id);
        using var cursor = await _collection.FindAsync(filter, cancellationToken: cancellationToken);
        return await cursor.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Order>> GetByCustomerIdAsync(
        Guid customerId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Order>.Filter.Eq(o => o.CustomerId, customerId);
        using var cursor = await _collection.FindAsync(filter, cancellationToken: cancellationToken);
        var results = await cursor.ToListAsync(cancellationToken);
        return results.AsReadOnly();
    }

    public async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var filter = Builders<Order>.Filter.Empty;
        using var cursor = await _collection.FindAsync(filter, cancellationToken: cancellationToken);
        var results = await cursor.ToListAsync(cancellationToken);
        return results.AsReadOnly();
    }

    public async Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        await _collection.InsertOneAsync(order, cancellationToken: cancellationToken);
    }

    public async Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Order>.Filter.Eq("_id", order.Id);
        await _collection.ReplaceOneAsync(filter, order, cancellationToken: cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Order>.Filter.Eq("_id", id);
        await _collection.DeleteOneAsync(filter, cancellationToken: cancellationToken);
    }
}
