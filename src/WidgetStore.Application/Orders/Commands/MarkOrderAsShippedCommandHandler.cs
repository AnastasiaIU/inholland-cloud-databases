using MediatR;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Orders.Models;

namespace WidgetStore.Application.Orders.Commands;

public sealed class MarkOrderAsShippedCommandHandler(
    IOrderRepository orderRepository)
    : IRequestHandler<MarkOrderAsShippedCommand, Order?>
{
    public async Task<Order?> Handle(
        MarkOrderAsShippedCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerId))
        {
            throw new ArgumentException(
                "Customer ID is required.");
        }

        if (string.IsNullOrWhiteSpace(request.OrderId))
        {
            throw new ArgumentException(
                "Order ID is required.");
        }

        var order = await orderRepository.GetByIdAsync(
            request.CustomerId,
            request.OrderId,
            cancellationToken);

        if (order is null)
        {
            return null;
        }

        // Making the same request again does not change the result.
        if (order.Status == "Shipped")
        {
            return order;
        }

        if (request.ShippingDate < order.OrderDate)
        {
            throw new ArgumentException(
                "Shipping date cannot be earlier than the order date.");
        }

        if (string.IsNullOrWhiteSpace(order.ETag))
        {
            throw new InvalidOperationException(
                "The order does not contain an ETag.");
        }

        var processingTime =
            request.ShippingDate - order.OrderDate;

        return await orderRepository.MarkAsShippedAsync(
            request.CustomerId,
            request.OrderId,
            order.ETag,
            request.ShippingDate,
            processingTime.TotalHours,
            cancellationToken);
    }
}
