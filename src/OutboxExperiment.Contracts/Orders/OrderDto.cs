namespace OutboxExperiment.Contracts.Orders;

public record OrderDto(Guid Id, string Sku, int Quantity);
