using System.Text.Json;
using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Orders.Models;

namespace WidgetStore.Infrastructure.QueueStorage;

public sealed class AzureOrderQueue(
    QueueServiceClient queueServiceClient,
    QueueStorageSettings settings) : IOrderQueue
{
    public async Task SendAsync(
        PlaceOrderMessage message,
        CancellationToken cancellationToken = default)
    {
        var queueClient = queueServiceClient.GetQueueClient(
            settings.OrdersQueueName);

        await queueClient.CreateIfNotExistsAsync(
            cancellationToken: cancellationToken);

        var json = JsonSerializer.Serialize(message);

        await queueClient.SendMessageAsync(
            json, cancellationToken);
    }
}
