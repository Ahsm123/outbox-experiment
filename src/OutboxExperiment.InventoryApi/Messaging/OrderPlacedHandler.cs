using OutboxExperiment.Contracts.Events;
using OutboxExperiment.InventoryApi.Services;
using OutboxExperiment.ServiceDefaults.Messaging;

namespace OutboxExperiment.InventoryApi.Messaging;

public sealed class OrderPlacedHandler(IInventoryService service) : IMessageHandler<OrderPlacedEvent>
{
    public async Task HandleAsync(OrderPlacedEvent message, CancellationToken ct)
    {
        await service.ReserveAsync(message, ct);
    }
}
