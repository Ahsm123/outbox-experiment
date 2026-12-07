namespace OutboxExperiment.Contracts.Events;

// MessageId is what the idempotent consumer deduplicates on, so it must stay the same across retries.
public record OrderPlacedEvent(Guid MessageId, Guid OrderId, string Sku, int Quantity);
