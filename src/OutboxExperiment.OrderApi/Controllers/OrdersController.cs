using Microsoft.AspNetCore.Mvc;
using OutboxExperiment.Contracts.Orders;
using OutboxExperiment.OrderApi.Extensions;
using OutboxExperiment.OrderApi.Services;

namespace OutboxExperiment.OrderApi.Controllers;

[ApiController]
[Route("api/v1/orders")]
public class OrdersController(IOrderService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(CreateOrderRequest request, CancellationToken ct)
    {
        var order = await service.CreateAsync(request, ct);
        return Ok(order.ToDto());
    }
}
