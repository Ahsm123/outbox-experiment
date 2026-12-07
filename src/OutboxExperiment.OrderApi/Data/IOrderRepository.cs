using OutboxExperiment.OrderApi.Models;

namespace OutboxExperiment.OrderApi.Data;

public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken ct);
    Task AddWithOutboxAsync(Order order, OutboxMessage outboxMessage, CancellationToken ct);
}
