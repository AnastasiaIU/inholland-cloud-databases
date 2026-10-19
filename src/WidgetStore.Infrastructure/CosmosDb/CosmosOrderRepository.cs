using System.Net;
using Microsoft.Azure.Cosmos;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Orders.Models;

namespace WidgetStore.Infrastructure.CosmosDb;

public sealed class CosmosOrderRepository(
    CosmosClient cosmosClient,
    CosmosDbSettings settings) : IOrderRepository
{
    private Container Container =>
        cosmosClient.GetContainer(
            settings.DatabaseName,
            settings.OrdersContainerName);

    public async Task<bool> TryCreateAsync(
        Order order,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await Container.CreateItemAsync(
                order,
                new PartitionKey(order.CustomerId),
                cancellationToken: cancellationToken);

            return true;
        }
        catch (CosmosException exception)
            when (exception.StatusCode == HttpStatusCode.Conflict)
        {
            return false;
        }
    }

    public async Task<Order?> GetByIdAsync(
        string customerId,
        string orderId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await Container.ReadItemAsync<Order>(
                orderId,
                new PartitionKey(customerId),
                cancellationToken: cancellationToken);

            return response.Resource;
        }
        catch (CosmosException exception)
            when (exception.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
    }
}
