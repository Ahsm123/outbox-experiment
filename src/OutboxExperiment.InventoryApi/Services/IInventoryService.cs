using OutboxExperiment.Contracts.Events;

namespace OutboxExperiment.InventoryApi.Services;

public interface IInventoryService
{
    Task ReserveAsync(OrderPlacedEvent orderPlaced, CancellationToken ct);
}
