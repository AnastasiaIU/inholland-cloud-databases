using Microsoft.Azure.Cosmos;

namespace WidgetStore.Infrastructure.CosmosDb;

public sealed class CosmosDbInitializer(
    CosmosClient cosmosClient,
    CosmosDbSettings settings)
{
    public async Task InitializeAsync()
    {
        var databaseResponse =
            await cosmosClient.CreateDatabaseIfNotExistsAsync(
                settings.DatabaseName);

        await databaseResponse.Database.CreateContainerIfNotExistsAsync(
            new ContainerProperties(
                settings.ProductsContainerName,
                partitionKeyPath: "/categoryId"));

        await databaseResponse.Database.CreateContainerIfNotExistsAsync(
            new ContainerProperties(
                settings.OrdersContainerName,
                partitionKeyPath: "/customerId"));

        await databaseResponse.Database.CreateContainerIfNotExistsAsync(
            new ContainerProperties(
                settings.CustomersContainerName,
                partitionKeyPath: "/id"));

        await databaseResponse.Database.CreateContainerIfNotExistsAsync(
            new ContainerProperties(
                settings.ReviewsContainerName,
                partitionKeyPath: "/productId"));
    }
}
