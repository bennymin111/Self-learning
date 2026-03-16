using MongoDB.Driver;
using Oms.Domain.Entities;
using Oms.Domain.Interfaces;

namespace Oms.Infrastructure.Persistence;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly IMongoCollection<Customer> _collection;

    public CustomerRepository(MongoDbContext context)
    {
        _collection = context.Customers;
    }

    public async Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Customer>.Filter.Eq("_id", id);
        using var cursor = await _collection.FindAsync(filter, cancellationToken: cancellationToken);
        return await cursor.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Customer>.Filter.Eq("email.value", email.Trim().ToLowerInvariant());
        using var cursor = await _collection.FindAsync(filter, cancellationToken: cancellationToken);
        return await cursor.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var filter = Builders<Customer>.Filter.Empty;
        using var cursor = await _collection.FindAsync(filter, cancellationToken: cancellationToken);
        var results = await cursor.ToListAsync(cancellationToken);
        return results.AsReadOnly();
    }

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        await _collection.InsertOneAsync(customer, cancellationToken: cancellationToken);
    }

    public async Task UpdateAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Customer>.Filter.Eq("_id", customer.Id);
        await _collection.ReplaceOneAsync(filter, customer, cancellationToken: cancellationToken);
    }
}
