using System.Text.Json;
using OutboxExperiment.Contracts.Events;
using OutboxExperiment.Contracts.Orders;
using OutboxExperiment.OrderApi.Data;
using OutboxExperiment.OrderApi.Messaging;
using OutboxExperiment.OrderApi.Models;
using OutboxExperiment.ServiceDefaults.Experiment;

namespace OutboxExperiment.OrderApi.Services;

public sealed class OrderService(
    IOrderRepository repository,
    IOrderPlacedPublisher publisher,
    ExperimentSettings settings,
    CrashInjector crashInjector,
    ILogger<OrderService> logger) : IOrderService
{
    public async Task<Order> CreateAsync(CreateOrderRequest request, CancellationToken ct)
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            Sku = request.Sku,
            Quantity = request.Quantity,
            CreatedAtUtc = DateTime.UtcNow
        };
        var orderPlaced = new OrderPlacedEvent(Guid.NewGuid(), order.Id, order.Sku, order.Quantity);

        if (settings.Variant is Variant.A)
        {
            // Dual-write
            await repository.AddAsync(order, ct);
            logger.LogInformation("Committed order {OrderId}", order.Id);

            await crashInjector.CrashIfConfiguredAsync(CrashPoint.S1, order.Id, ct);

            await publisher.PublishAsync(orderPlaced, ct);
            logger.LogInformation("Published message {MessageId} for order {OrderId}", orderPlaced.MessageId, order.Id);
        }
        else
        {
            // Outbox:
            var outboxMessage = new OutboxMessage
            {
                Id = orderPlaced.MessageId,
                OrderId = order.Id,
                Payload = JsonSerializer.Serialize(orderPlaced),
                CreatedAtUtc = order.CreatedAtUtc
            };
            await repository.AddWithOutboxAsync(order, outboxMessage, ct);
            logger.LogInformation("Committed order {OrderId} with outbox message {MessageId}", order.Id, orderPlaced.MessageId);

            await crashInjector.CrashIfConfiguredAsync(CrashPoint.S1, order.Id, ct);
        }

        return order;
    }
}
