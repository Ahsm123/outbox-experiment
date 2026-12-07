namespace OutboxExperiment.ServiceDefaults.Experiment;

public enum Variant
{
    // Naive dual write: commit the order, then publish directly.
    A,

    // Transactional outbox + polling relay, consumer without deduplication.
    B1,

    // Transactional outbox + polling relay, idempotent consumer.
    B2
}
