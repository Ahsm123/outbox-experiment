using OutboxExperiment.Contracts.Events;

namespace OutboxExperiment.OrderApi.Messaging;

public interface IOrderPlacedPublisher
{
    Task PublishAsync(OrderPlacedEvent orderPlaced, CancellationToken ct);
}
