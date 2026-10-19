using System.Text.Json;
using Azure.Storage.Queues;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Orders.Models;

namespace WidgetStore.Infrastructure.QueueStorage;

public sealed class AzureOrderQueue(
    QueueServiceClient queueServiceClient,
    QueueStorageSettings settings) : IOrderQueue
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task SendAsync(
        PlaceOrderMessage message,
        CancellationToken cancellationToken = default)
    {
        var queueClient = queueServiceClient.GetQueueClient(
            settings.OrdersQueueName);

        await queueClient.CreateIfNotExistsAsync(
            cancellationToken: cancellationToken);

        var json = JsonSerializer.Serialize(
            message, JsonOptions);

        await queueClient.SendMessageAsync(
            json, cancellationToken);
    }
}
