using MediatR;
using Microsoft.AspNetCore.Mvc;
using WidgetStore.Api.Contracts.Orders;
using WidgetStore.Application.Orders.Commands;
using WidgetStore.Application.Orders.Queries;

namespace WidgetStore.Api.Controllers;

[ApiController]
[Route("api/customers/{customerId}/orders")]
public sealed class OrdersController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> PlaceOrder(
        string customerId,
        PlaceOrderRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var items = request.Items
                .Select(item => new PlaceOrderItem(
                    item.ProductId,
                    item.CategoryId,
                    item.Quantity))
                .ToList();

            var orderId = await mediator.Send(
                new PlaceOrderCommand(customerId, items),
                cancellationToken);

            return AcceptedAtAction(
                nameof(GetOrder),
                new
                {
                    customerId,
                    orderId
                },
                new
                {
                    orderId,
                    status = "Accepted"
                });
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                error = exception.Message
            });
        }
    }

    [HttpGet("{orderId}")]
    public async Task<IActionResult> GetOrder(
        string customerId,
        string orderId,
        CancellationToken cancellationToken)
    {
        var order = await mediator.Send(
            new GetOrderQuery(customerId, orderId),
            cancellationToken);

        return order is null
            ? NotFound()
            : Ok(order);
    }
}
