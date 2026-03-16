using Oms.Domain.Enums;

namespace Oms.Domain.Events;

public sealed class OrderStatusChangedEvent : DomainEvent
{
    public required string OrderId { get; init; }
    public required OrderStatus OldStatus { get; init; }
    public required OrderStatus NewStatus { get; init; }
}
