using MongoDB.Driver;
using Oms.Domain.Entities;
using Oms.Domain.Interfaces;

namespace Oms.Infrastructure.Persistence;

public sealed class ProductRepository : IProductRepository
{
    private readonly IMongoCollection<Product> _collection;

    public ProductRepository(MongoDbContext context)
    {
        _collection = context.Products;
    }

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Product>.Filter.Eq("_id", id);
        using var cursor = await _collection.FindAsync(filter, cancellationToken: cancellationToken);
        return await cursor.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> GetByCategoryAsync(
        string category, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Product>.Filter.Eq(p => p.Category, category);
        using var cursor = await _collection.FindAsync(filter, cancellationToken: cancellationToken);
        var results = await cursor.ToListAsync(cancellationToken);
        return results.AsReadOnly();
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var filter = Builders<Product>.Filter.Empty;
        using var cursor = await _collection.FindAsync(filter, cancellationToken: cancellationToken);
        var results = await cursor.ToListAsync(cancellationToken);
        return results.AsReadOnly();
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await _collection.InsertOneAsync(product, cancellationToken: cancellationToken);
    }

    public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Product>.Filter.Eq("_id", product.Id);
        await _collection.ReplaceOneAsync(filter, product, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Searches products by matching the query as a case-insensitive regex against Name or Description.
    /// </summary>
    public async Task<IReadOnlyList<Product>> SearchAsync(
        string query, CancellationToken cancellationToken = default)
    {
        var regex = new MongoDB.Bson.BsonRegularExpression(query, "i");

        var nameFilter = Builders<Product>.Filter.Regex(p => p.Name, regex);
        var descriptionFilter = Builders<Product>.Filter.Regex(p => p.Description, regex);
        var filter = Builders<Product>.Filter.Or(nameFilter, descriptionFilter);

        using var cursor = await _collection.FindAsync(filter, cancellationToken: cancellationToken);
        var results = await cursor.ToListAsync(cancellationToken);
        return results.AsReadOnly();
    }
}
