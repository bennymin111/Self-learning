using System.Collections.Concurrent;
using System.Text.Json;
using Oms.Domain.Interfaces;

namespace Oms.Infrastructure.Messaging;

/// <summary>
/// In-memory IMessageBus implementation for development and testing without a running RabbitMQ instance.
/// Messages are serialized and deserialized through JSON to mimic real message bus behaviour,
/// ensuring that handlers receive a deserialized copy rather than the original object reference.
/// </summary>
public sealed class InMemoryMessageBus : IMessageBus
{
    private readonly ConcurrentDictionary<string, List<Func<byte[], Task>>> _handlers = new();
    private readonly JsonSerializerOptions _jsonOptions;

    public InMemoryMessageBus()
    {
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };
    }

    public async Task PublishAsync<T>(string topic, T message, CancellationToken cancellationToken = default)
    {
        var payload = JsonSerializer.SerializeToUtf8Bytes(message, _jsonOptions);

        if (!_handlers.TryGetValue(topic, out var handlers))
        {
            return;
        }

        // Invoke each registered handler with a copy of the serialized payload.
        foreach (var handler in handlers)
        {
            await handler(payload);
        }
    }

    public Task SubscribeAsync<T>(string topic, Func<T, Task> handler, CancellationToken cancellationToken = default)
    {
        var handlers = _handlers.GetOrAdd(topic, _ => []);

        handlers.Add(async payload =>
        {
            var message = JsonSerializer.Deserialize<T>(payload, _jsonOptions);

            if (message is not null)
            {
                await handler(message);
            }
        });

        return Task.CompletedTask;
    }
}
