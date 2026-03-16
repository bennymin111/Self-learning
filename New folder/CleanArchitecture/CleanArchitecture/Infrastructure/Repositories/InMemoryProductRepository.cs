using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Interfaces;
using System.Collections.Concurrent;

namespace CleanArchitecture.Infrastructure.Repositories;

/// <summary>
/// In-memory implementation of IProductRepository.
///
/// Key responsibility: use Product.Reconstitute(...) when rebuilding entities
/// from storage. This is the "existing entity" factory — it restores saved
/// state without generating a new Id or re-running creation-time logic.
///
/// Swap this class for a MongoRepository or EfRepository without touching
/// the Domain or Application layers — that's the Clean Architecture payoff.
/// </summary>
public class InMemoryProductRepository : IProductRepository
{
    // Thread-safe dictionary simulates persistent storage
    private readonly ConcurrentDictionary<Guid, StoredProduct> _store = new();

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        if (!_store.TryGetValue(id, out var row))
            return Task.FromResult<Product?>(null);

        // Factory: reconstitute from stored data — no new Id, no new timestamp
        var product = Product.Reconstitute(
            row.Id, row.Name, row.Description,
            row.Price, row.Stock, row.CreatedAt, row.UpdatedAt);

        return Task.FromResult<Product?>(product);
    }

    public Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default)
    {
        // Reconstitute every row back into a domain entity
        var products = _store.Values
            .Select(row => Product.Reconstitute(
                row.Id, row.Name, row.Description,
                row.Price, row.Stock, row.CreatedAt, row.UpdatedAt))
            .ToList();

        return Task.FromResult<IReadOnlyList<Product>>(products);
    }

    public Task AddAsync(Product product, CancellationToken ct = default)
    {
        // Persist as a plain data row — no domain logic here
        _store[product.Id] = ToRow(product);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Product product, CancellationToken ct = default)
    {
        _store[product.Id] = ToRow(product);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        _store.TryRemove(id, out _);
        return Task.CompletedTask;
    }

    // Internal row — a plain data struct, NOT a domain entity
    private static StoredProduct ToRow(Product p) =>
        new(p.Id, p.Name, p.Description, p.Price, p.Stock, p.CreatedAt, p.UpdatedAt);

    private record StoredProduct(
        Guid     Id,
        string   Name,
        string   Description,
        decimal  Price,
        int      Stock,
        DateTime CreatedAt,
        DateTime UpdatedAt);
}
