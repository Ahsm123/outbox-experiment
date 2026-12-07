using System.Text.Json;
using OutboxExperiment.Contracts.Events;
using OutboxExperiment.ServiceDefaults.Messaging;
using RabbitMQ.Client;

namespace OutboxExperiment.OrderApi.Messaging;

public sealed class OrderPlacedPublisher(IConnection connection) : IOrderPlacedPublisher
{
    public async Task PublishAsync(OrderPlacedEvent orderPlaced, CancellationToken ct)
    {
        // Publisher confirms with tracking: the publish only completes when RabbitMQ has confirmed
        // the message, and throws if it was rejected. This is what lets the relay know it succeeded.
        var options = new CreateChannelOptions(
            publisherConfirmationsEnabled: true,
            publisherConfirmationTrackingEnabled: true);
        await using var channel = await connection.CreateChannelAsync(options, ct);

        var properties = new BasicProperties
        {
            MessageId = orderPlaced.MessageId.ToString(),
            Persistent = true
        };
        var body = JsonSerializer.SerializeToUtf8Bytes(orderPlaced);

        await channel.BasicPublishAsync(
            exchange: "",
            routingKey: Queues.OrderPlaced,
            mandatory: true,
            basicProperties: properties,
            body: body,
            cancellationToken: ct);
    }
}
