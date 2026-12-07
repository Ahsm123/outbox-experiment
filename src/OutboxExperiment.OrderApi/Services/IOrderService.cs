using OutboxExperiment.Contracts.Orders;
using OutboxExperiment.OrderApi.Models;

namespace OutboxExperiment.OrderApi.Services;

public interface IOrderService
{
    Task<Order> CreateAsync(CreateOrderRequest request, CancellationToken ct);
}
