namespace Oms.Application.Contracts;

public record OrderStatusChangedMessage(
    Guid OrderId,
    string OldStatus,
    string NewStatus,
    DateTime ChangedAt);
