namespace OutboxExperiment.ServiceDefaults.Experiment;

public enum CrashPoint
{
    None,

    // Order service: right after the order is committed.
    S1,

    // Relay: after RabbitMQ confirmed the publish, before the outbox row is marked as sent.
    S2,

    // Consumer: after the reservation is committed, before the message is acked.
    S3
}
