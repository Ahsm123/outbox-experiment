namespace OutboxExperiment.Contracts.Orders;

public record CreateOrderRequest(string Sku, int Quantity);
