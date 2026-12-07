namespace OutboxExperiment.InventoryApi.Data;

public interface IInventoryRepository
{
    Task ReserveAsync(Guid orderId, string sku, int quantity, CancellationToken ct);
    Task<bool> ReserveOnceAsync(Guid messageId, Guid orderId, string sku, int quantity, CancellationToken ct);
}
