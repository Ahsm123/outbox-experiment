using System.Text.Json;
using OutboxExperiment.Contracts.Events;
using OutboxExperiment.OrderApi.Data;
using OutboxExperiment.OrderApi.Messaging;
using OutboxExperiment.ServiceDefaults.Experiment;

namespace OutboxExperiment.OrderApi.Services;

public sealed class OutboxRelayService(
    IOutboxRepository repository,
    IOrderPlacedPublisher publisher,
    CrashInjector crashInjector,
    ILogger<OutboxRelayService> logger) : IOutboxRelayService
{
    public async Task RelayUnsentAsync(CancellationToken ct)
    {
        var messages = await repository.GetUnsentAsync(ct);
        foreach (var message in messages)
        {
            var orderPlaced = JsonSerializer.Deserialize<OrderPlacedEvent>(message.Payload)!;

            // Publish and "mark sent" are separate writes. A crash between them means the message
            // is published again after restart, because the relay don't know if first publish succeeded.
            await publisher.PublishAsync(orderPlaced, ct);
            logger.LogInformation("Relay published message {MessageId} for order {OrderId}", message.Id, message.OrderId);

            await crashInjector.CrashIfConfiguredAsync(CrashPoint.S2, message.OrderId, ct);

            await repository.MarkSentAsync(message.Id, ct);
            logger.LogInformation("Relay marked message {MessageId} as sent for order {OrderId}", message.Id, message.OrderId);
        }
    }
}
