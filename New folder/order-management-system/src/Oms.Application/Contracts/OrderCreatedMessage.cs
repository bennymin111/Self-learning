namespace Oms.Application.Contracts;

public record OrderCreatedMessage(
    Guid OrderId,
    Guid CustomerId,
    decimal TotalAmount,
    DateTime CreatedAt);
