using Microsoft.Azure.Cosmos;
using System.Net;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Common;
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

    public async Task<Order?> MarkAsShippedAsync(
        string customerId,
        string orderId,
        string etag,
        DateTimeOffset shippingDate,
        double processingTimeHours,
        CancellationToken cancellationToken = default)
    {
        var requestOptions = new PatchItemRequestOptions
        {
            IfMatchEtag = etag
        };

        try
        {
            var response = await Container.PatchItemAsync<Order>(
                id: orderId,
                partitionKey: new PartitionKey(customerId),
                patchOperations:
                [
                    PatchOperation.Set(
                    "/status",
                    "Shipped"),

                PatchOperation.Set(
                    "/shippingDate",
                    shippingDate),

                PatchOperation.Set(
                    "/processingTimeHours",
                    processingTimeHours)
                ],
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);

            return response.Resource;
        }
        catch (CosmosException exception)
            when (exception.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
        catch (CosmosException exception)
            when (exception.StatusCode ==
                  HttpStatusCode.PreconditionFailed)
        {
            throw new ConcurrencyException(
                "The order was changed by another operation. "
                + "Retrieve the latest order and try again.");
        }
    }

    public async Task<IReadOnlyList<Order>> GetByCustomerAsync(
        string customerId,
        CancellationToken cancellationToken = default)
    {
        var query = new QueryDefinition(
                """
            SELECT *
            FROM orders o
            WHERE o.customerId = @customerId
            ORDER BY o.orderDate DESC
            """)
            .WithParameter("@customerId", customerId);

        using var iterator = Container.GetItemQueryIterator<Order>(
            query,
            requestOptions: new QueryRequestOptions
            {
                PartitionKey = new PartitionKey(customerId)
            });

        var orders = new List<Order>();

        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync(
                cancellationToken);

            orders.AddRange(response);
        }

        return orders;
    }

    public async Task<OrderProcessingMetrics> GetProcessingMetricsAsync(
        CancellationToken cancellationToken = default)
    {
        var query = new QueryDefinition(
            """
        SELECT VALUE o.processingTimeHours
        FROM orders o
        WHERE o.status = "Shipped"
          AND IS_DEFINED(o.processingTimeHours)
          AND NOT IS_NULL(o.processingTimeHours)
        """);

        using var iterator =
            Container.GetItemQueryIterator<double>(query);

        var processingTimes = new List<double>();

        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync(
                cancellationToken);

            processingTimes.AddRange(response);
        }

        if (processingTimes.Count == 0)
        {
            return new OrderProcessingMetrics(
                ShippedOrderCount: 0,
                AverageProcessingTimeHours: 0,
                MinimumProcessingTimeHours: 0,
                MaximumProcessingTimeHours: 0);
        }

        return new OrderProcessingMetrics(
            ShippedOrderCount: processingTimes.Count,
            AverageProcessingTimeHours: processingTimes.Average(),
            MinimumProcessingTimeHours: processingTimes.Min(),
            MaximumProcessingTimeHours: processingTimes.Max());
    }
}
