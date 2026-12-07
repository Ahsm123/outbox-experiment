namespace OutboxExperiment.OrderApi.Models;

public sealed class OutboxMessage
{
    // Same as the event's MessageId, so a resent message keeps its identity.
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public required string Payload { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? SentAtUtc { get; set; }
}
