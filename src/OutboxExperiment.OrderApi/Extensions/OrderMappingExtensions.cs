using OutboxExperiment.Contracts.Orders;
using OutboxExperiment.OrderApi.Models;

namespace OutboxExperiment.OrderApi.Extensions;

public static class OrderMappingExtensions
{
    public static OrderDto ToDto(this Order order) =>
        new(order.Id, order.Sku, order.Quantity);
}
