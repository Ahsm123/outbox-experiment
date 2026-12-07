using OutboxExperiment.Contracts.Events;
using OutboxExperiment.InventoryApi.Data;
using OutboxExperiment.ServiceDefaults.Experiment;

namespace OutboxExperiment.InventoryApi.Services;

public sealed class InventoryService(
    IInventoryRepository repository,
    ExperimentSettings settings,
    ILogger<InventoryService> logger) : IInventoryService
{
    public async Task ReserveAsync(OrderPlacedEvent orderPlaced, CancellationToken ct)
    {
        if (settings.Variant is Variant.B2)
        {
            // Idempotent consumer: deduplicate on MessageId.
            var reserved = await repository.ReserveOnceAsync(
                orderPlaced.MessageId, orderPlaced.OrderId, orderPlaced.Sku, orderPlaced.Quantity, ct);
            if (!reserved)
            {
                logger.LogInformation("Skipped duplicate message {MessageId} for order {OrderId}",
                    orderPlaced.MessageId, orderPlaced.OrderId);
                return;
            }
        }
        else
        {
            // Not idempotent: every delivery reserves stock again.
            await repository.ReserveAsync(orderPlaced.OrderId, orderPlaced.Sku, orderPlaced.Quantity, ct);
        }

        logger.LogInformation("Reserved {Quantity} x {Sku} for order {OrderId}",
            orderPlaced.Quantity, orderPlaced.Sku, orderPlaced.OrderId);
    }
}
