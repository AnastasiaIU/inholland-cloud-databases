using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Orders.Models;

namespace WidgetStore.Functions;

public sealed class ProcessOrderFunction(
    IOrderRepository orderRepository,
    ILogger<ProcessOrderFunction> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    [Function(nameof(ProcessOrderFunction))]
    public async Task Run(
        [QueueTrigger(
            "%OrdersQueueName%",
            Connection = "AzureWebJobsStorage")]
        string messageBody,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Received order queue message.");

        var message =
            JsonSerializer.Deserialize<PlaceOrderMessage>(
                messageBody,
                JsonOptions);

        if (message is null)
        {
            throw new InvalidOperationException(
                "The order queue message could not be deserialized.");
        }

        var order = new Order
        {
            Id = message.OrderId,
            CustomerId = message.CustomerId,
            Status = "Processed",
            OrderDate = message.OrderDate,
            ShippingDate = null,
            ProcessingTimeHours = null,
            Items = message.Items,
            TotalPrice = message.TotalPrice,
            SourceMessageId = message.MessageId
        };

        var created = await orderRepository.TryCreateAsync(
            order,
            cancellationToken);

        if (created)
        {
            logger.LogInformation(
                "Order {OrderId} was created for customer {CustomerId}.",
                order.Id,
                order.CustomerId);
        }
        else
        {
            logger.LogWarning(
                "Order {OrderId} already exists. "
                + "The duplicate queue message was ignored.",
                order.Id);
        }
    }
}
