namespace OutboxExperiment.OrderApi.Models;

public sealed class Order
{
    public Guid Id { get; set; }
    public required string Sku { get; set; }
    public int Quantity { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
