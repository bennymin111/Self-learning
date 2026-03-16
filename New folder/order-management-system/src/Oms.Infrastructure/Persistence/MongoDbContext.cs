using Microsoft.Extensions.Configuration;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using Oms.Domain.Entities;

namespace Oms.Infrastructure.Persistence;

public sealed class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MongoDb")
            ?? throw new InvalidOperationException("MongoDb connection string is not configured.");

        var databaseName = configuration["MongoDb:DatabaseName"] ?? "oms";

        ConfigureSerialization();

        var client = new MongoClient(connectionString);
        _database = client.GetDatabase(databaseName);
    }

    public IMongoCollection<Order> Orders => _database.GetCollection<Order>("orders");
    public IMongoCollection<Customer> Customers => _database.GetCollection<Customer>("customers");
    public IMongoCollection<Product> Products => _database.GetCollection<Product>("products");

    private static void ConfigureSerialization()
    {
        // Use camelCase field names in MongoDB documents.
        var conventionPack = new ConventionPack
        {
            new CamelCaseElementNameConvention(),
            new IgnoreExtraElementsConvention(true)
        };

        ConventionRegistry.Register("OmsConventions", conventionPack, _ => true);

#pragma warning disable CS0618 // BsonSerializer.RegisterSerializer overload is obsolete but still functional
        // Store decimals as Decimal128 for precision, and GUIDs as standard format.
        try
        {
            BsonSerializer.RegisterSerializer(new DecimalSerializer(BsonType.Decimal128));
        }
        catch (BsonSerializationException)
        {
            // Serializer already registered — safe to ignore on repeated calls.
        }

        try
        {
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
        }
        catch (BsonSerializationException)
        {
            // Serializer already registered.
        }
#pragma warning restore CS0618
    }
}
