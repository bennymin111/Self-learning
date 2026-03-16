using Oms.Domain.Interfaces;

namespace Oms.Application.Tests.Spies;

// Spies record information about how they were called — used to verify indirect outputs.
// After the test runs, you can inspect PublishCallCount, LastTopic, LastMessage, and
// AllPublishedMessages to assert that the system under test published the right events.
public class SpyMessageBus : IMessageBus
{
    private readonly List<(string Topic, object Message)> _publishedMessages = new();

    public int PublishCallCount => _publishedMessages.Count;
    public string? LastTopic => _publishedMessages.Count > 0 ? _publishedMessages[^1].Topic : null;
    public object? LastMessage => _publishedMessages.Count > 0 ? _publishedMessages[^1].Message : null;
    public IReadOnlyList<(string Topic, object Message)> AllPublishedMessages => _publishedMessages.AsReadOnly();

    public Task PublishAsync<T>(string topic, T message, CancellationToken cancellationToken = default)
    {
        _publishedMessages.Add((topic, message!));
        return Task.CompletedTask;
    }

    public Task SubscribeAsync<T>(string topic, Func<T, Task> handler, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
