using MediatR;
using Microsoft.AspNetCore.Mvc;
using WidgetStore.Api.Contracts.Orders;
using WidgetStore.Application.Common;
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

    [HttpPut("{orderId}/shipping")]
    public async Task<IActionResult> MarkAsShipped(
        string customerId,
        string orderId,
        MarkOrderAsShippedRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var order = await mediator.Send(
                new MarkOrderAsShippedCommand(
                    customerId,
                    orderId,
                    request.ShippingDate),
                cancellationToken);

            return order is null
                ? NotFound(new
                {
                    error = "Order was not found."
                })
                : Ok(order);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                error = exception.Message
            });
        }
        catch (ConcurrencyException exception)
        {
            return Conflict(new
            {
                error = exception.Message
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetCustomerOrders(
        string customerId,
        CancellationToken cancellationToken)
    {
        try
        {
            var orders = await mediator.Send(
                new GetCustomerOrdersQuery(customerId),
                cancellationToken);

            return Ok(orders);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                error = exception.Message
            });
        }
    }
}
