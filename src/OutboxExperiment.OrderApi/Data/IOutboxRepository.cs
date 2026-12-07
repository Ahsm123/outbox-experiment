using OutboxExperiment.OrderApi.Models;

namespace OutboxExperiment.OrderApi.Data;

public interface IOutboxRepository
{
    Task<IReadOnlyList<OutboxMessage>> GetUnsentAsync(CancellationToken ct);
    Task MarkSentAsync(Guid id, CancellationToken ct);
}
