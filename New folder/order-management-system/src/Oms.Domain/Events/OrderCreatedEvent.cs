namespace Oms.Domain.Events;

public sealed class OrderCreatedEvent : DomainEvent
{
    public required string OrderId { get; init; }
    public required string CustomerId { get; init; }
}
