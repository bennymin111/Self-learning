using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Oms.Domain.Interfaces;
using Oms.Infrastructure.Caching;
using Oms.Infrastructure.Graph;
using Oms.Infrastructure.Messaging;
using Oms.Infrastructure.Persistence;
using StackExchange.Redis;

namespace Oms.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        // MongoDB
        services.AddSingleton<MongoDbContext>();

        // Repositories (scoped — one instance per request)
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();

        // Redis cache
        var redisConnectionString = config.GetConnectionString("Redis") ?? "localhost:6379";
        services.AddSingleton<IConnectionMultiplexer>(_ =>
            ConnectionMultiplexer.Connect(redisConnectionString));
        services.AddSingleton<ICacheService, RedisCacheService>();

        // Messaging — RabbitMQ via the async-first 7.1 client
        services.AddSingleton<IMessageBus, RabbitMqMessageBus>();

        // Graph service
        services.AddSingleton<IGraphService, InMemoryGraphService>();

        return services;
    }
}
