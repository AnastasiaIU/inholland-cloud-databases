using MediatR;
using Microsoft.AspNetCore.Mvc;
using WidgetStore.Api.Contracts.Orders;
using WidgetStore.Application.Orders.Commands;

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
                nameof(GetOrderPlaceholder),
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
    public IActionResult GetOrderPlaceholder(
        string customerId,
        string orderId)
    {
        return StatusCode(
            StatusCodes.Status501NotImplemented,
            new
            {
                message = "Order retrieval will be implemented next.",
                customerId,
                orderId
            });
    }
}
