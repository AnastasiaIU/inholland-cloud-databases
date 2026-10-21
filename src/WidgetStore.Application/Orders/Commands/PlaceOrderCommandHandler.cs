using MediatR;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Orders.Models;

namespace WidgetStore.Application.Orders.Commands;

public sealed class PlaceOrderCommandHandler(
    IProductRepository productRepository,
    ICustomerRepository customerRepository,
    IOrderQueue orderQueue)
    : IRequestHandler<PlaceOrderCommand, string>
{
    public async Task<string> Handle(
        PlaceOrderCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerId))
        {
            throw new ArgumentException("Customer ID is required.");
        }

        if (request.Items.Count == 0)
        {
            throw new ArgumentException(
                "An order must contain at least one product.");
        }

        var customer = await customerRepository.GetByIdAsync(
            request.CustomerId,
            cancellationToken);

        if (customer is null)
        {
            throw new ArgumentException(
                $"Customer '{request.CustomerId}' was not found.");
        }

        var orderItems = new List<OrderItem>();

        foreach (var requestedItem in request.Items)
        {
            if (requestedItem.Quantity <= 0)
            {
                throw new ArgumentException(
                    "Product quantity must be greater than zero.");
            }

            var product = await productRepository.GetByIdAsync(
                requestedItem.CategoryId,
                requestedItem.ProductId,
                cancellationToken);

            if (product is null)
            {
                throw new ArgumentException(
                    $"Product '{requestedItem.ProductId}' was not found.");
            }

            if (!product.IsAvailable)
            {
                throw new ArgumentException(
                    $"Product '{product.Name}' is not available.");
            }

            orderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                CategoryId = product.CategoryId,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = requestedItem.Quantity
            });
        }

        var orderId = $"order-{Guid.NewGuid():N}";

        var message = new PlaceOrderMessage
        {
            MessageId = $"message-{Guid.NewGuid():N}",
            OrderId = orderId,
            CustomerId = request.CustomerId.Trim(),
            OrderDate = DateTimeOffset.UtcNow,
            Items = orderItems,
            TotalPrice = orderItems.Sum(
                item => item.UnitPrice * item.Quantity)
        };

        await orderQueue.SendAsync(message, cancellationToken);

        return orderId;
    }
}
