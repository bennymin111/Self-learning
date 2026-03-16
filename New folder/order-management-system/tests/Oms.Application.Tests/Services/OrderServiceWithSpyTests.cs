using FluentAssertions;
using Oms.Application.Tests.Spies;
using Oms.Domain.Events;

namespace Oms.Application.Tests.Services;

// Demonstrates using a Spy instead of Moq.
// Spies record how they were called so you can inspect interactions after the fact.
// This is useful for verifying side effects like event publishing — you check the
// spy's recorded data rather than setting up expectations upfront.
public class OrderServiceWithSpyTests
{
    [Fact]
    public async Task PublishAsync_RecordsTopicAndMessage()
    {
        // Arrange
        var spy = new SpyMessageBus();
        var @event = new OrderCreatedEvent
        {
            OrderId = "order-42",
            CustomerId = "cust-7"
        };

        // Act — publish an event through the spy
        await spy.PublishAsync("orders.created", @event);

        // Assert — the spy recorded the call details
        spy.PublishCallCount.Should().Be(1);
        spy.LastTopic.Should().Be("orders.created");
        spy.LastMessage.Should().BeOfType<OrderCreatedEvent>();
    }

    [Fact]
    public async Task PublishAsync_MultipleCalls_RecordsAll()
    {
        // Arrange
        var spy = new SpyMessageBus();

        // Act — publish multiple events
        await spy.PublishAsync("orders.created", new OrderCreatedEvent
        {
            OrderId = "order-1",
            CustomerId = "cust-1"
        });

        await spy.PublishAsync("orders.status-changed", new OrderStatusChangedEvent
        {
            OrderId = "order-1",
            OldStatus = Domain.Enums.OrderStatus.Pending,
            NewStatus = Domain.Enums.OrderStatus.Confirmed
        });

        // Assert — both calls were recorded
        spy.PublishCallCount.Should().Be(2);
        spy.AllPublishedMessages.Should().HaveCount(2);

        spy.AllPublishedMessages[0].Topic.Should().Be("orders.created");
        spy.AllPublishedMessages[0].Message.Should().BeOfType<OrderCreatedEvent>();

        spy.AllPublishedMessages[1].Topic.Should().Be("orders.status-changed");
        spy.AllPublishedMessages[1].Message.Should().BeOfType<OrderStatusChangedEvent>();
    }

    [Fact]
    public async Task PublishAsync_LastMessage_ReflectsLatestCall()
    {
        // Arrange
        var spy = new SpyMessageBus();

        await spy.PublishAsync("first-topic", new OrderCreatedEvent
        {
            OrderId = "order-1",
            CustomerId = "cust-1"
        });

        await spy.PublishAsync("second-topic", new OrderCreatedEvent
        {
            OrderId = "order-2",
            CustomerId = "cust-2"
        });

        // Assert — LastTopic and LastMessage always reflect the most recent call
        spy.LastTopic.Should().Be("second-topic");
        var lastEvent = spy.LastMessage.Should().BeOfType<OrderCreatedEvent>().Subject;
        lastEvent.OrderId.Should().Be("order-2");
    }

    [Fact]
    public void BeforeAnyCalls_SpyHasEmptyState()
    {
        // Arrange
        var spy = new SpyMessageBus();

        // Assert — no calls have been made yet
        spy.PublishCallCount.Should().Be(0);
        spy.LastTopic.Should().BeNull();
        spy.LastMessage.Should().BeNull();
        spy.AllPublishedMessages.Should().BeEmpty();
    }

    [Fact]
    public async Task PublishAsync_WithCorrectData_VerifiesEventContents()
    {
        // Arrange — simulate what a service would do after creating an order
        var spy = new SpyMessageBus();
        var orderId = "order-99";
        var customerId = "cust-42";

        // Act — this is what the service would call
        await spy.PublishAsync("orders.created", new OrderCreatedEvent
        {
            OrderId = orderId,
            CustomerId = customerId
        });

        // Assert — verify the spy captured the correct event data
        spy.PublishCallCount.Should().Be(1);
        var published = spy.LastMessage as OrderCreatedEvent;
        published.Should().NotBeNull();
        published!.OrderId.Should().Be("order-99");
        published.CustomerId.Should().Be("cust-42");
    }
}
