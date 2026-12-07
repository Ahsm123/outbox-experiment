using System.Text.Json;
using OutboxExperiment.Contracts.Events;
using OutboxExperiment.ServiceDefaults.Experiment;
using OutboxExperiment.ServiceDefaults.Messaging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace OutboxExperiment.InventoryApi.Messaging;

public sealed class OrderPlacedWorker(
    IConnection connection,
    IServiceScopeFactory scopeFactory,
    CrashInjector crashInjector,
    ILogger<OrderPlacedWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);
        await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false, stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (_, delivery) =>
        {
            var orderPlaced = JsonSerializer.Deserialize<OrderPlacedEvent>(delivery.Body.Span)!;
            logger.LogInformation(
                "Received message {MessageId} for order {OrderId} (redelivered: {Redelivered})",
                orderPlaced.MessageId, orderPlaced.OrderId, delivery.Redelivered);

            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var handler = scope.ServiceProvider.GetRequiredService<IMessageHandler<OrderPlacedEvent>>();
                await handler.HandleAsync(orderPlaced, stoppingToken);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Failed to handle message {MessageId}", orderPlaced.MessageId);
                await channel.BasicNackAsync(delivery.DeliveryTag, multiple: false, requeue: true, stoppingToken);
                return;
            }

            await crashInjector.CrashIfConfiguredAsync(CrashPoint.S3, orderPlaced.OrderId, stoppingToken);

            // Manual ack only after the reservation is committed. If crash before this line
            // RabbitMQ redelivers the message.
            await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, stoppingToken);
        };

        await channel.BasicConsumeAsync(Queues.OrderPlaced, autoAck: false, consumer, stoppingToken);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
