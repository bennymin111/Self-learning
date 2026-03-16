using Oms.Application.Contracts;
using Oms.Domain.Interfaces;

namespace Oms.Api.BackgroundServices;

public class OrderEventProcessor(IMessageBus messageBus, ILogger<OrderEventProcessor> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("OrderEventProcessor starting — subscribing to order events");

        await messageBus.SubscribeAsync<OrderCreatedMessage>(
            "order.created",
            async message =>
            {
                logger.LogInformation(
                    "Order created event received: OrderId={OrderId}, CustomerId={CustomerId}, Total={TotalAmount}",
                    message.OrderId, message.CustomerId, message.TotalAmount);

                // Process the event asynchronously (e.g., send confirmation email, update analytics)
                await Task.CompletedTask;
            },
            stoppingToken);

        await messageBus.SubscribeAsync<OrderStatusChangedMessage>(
            "order.status-changed",
            async message =>
            {
                logger.LogInformation(
                    "Order status changed event received: OrderId={OrderId}, {OldStatus} -> {NewStatus}",
                    message.OrderId, message.OldStatus, message.NewStatus);

                // Process the event asynchronously (e.g., notify customer, trigger shipping)
                await Task.CompletedTask;
            },
            stoppingToken);

        // Keep the background service alive until the host shuts down
        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("OrderEventProcessor stopping");
        }
    }
}
