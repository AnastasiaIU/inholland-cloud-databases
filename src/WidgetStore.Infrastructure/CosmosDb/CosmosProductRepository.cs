using System.Net;
using Microsoft.Azure.Cosmos;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Products.Models;

namespace WidgetStore.Infrastructure.CosmosDb;

public sealed class CosmosProductRepository(
    CosmosClient cosmosClient,
    CosmosDbSettings settings) : IProductRepository
{
    private Container Container =>
        cosmosClient.GetContainer(
            settings.DatabaseName,
            settings.ProductsContainerName);

    public async Task<Product?> GetByIdAsync(
        string categoryId,
        string productId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await Container.ReadItemAsync<Product>(
                productId,
                new PartitionKey(categoryId),
                cancellationToken: cancellationToken);

            return response.Resource;
        }
        catch (CosmosException exception)
            when (exception.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task<IReadOnlyList<Product>> GetByCategoryAsync(
        string categoryId,
        CancellationToken cancellationToken = default)
    {
        var query = new QueryDefinition(
                """
                SELECT *
                FROM products p
                WHERE p.categoryId = @categoryId
                """)
            .WithParameter("@categoryId", categoryId);

        using var iterator = Container.GetItemQueryIterator<Product>(
            query,
            requestOptions: new QueryRequestOptions
            {
                PartitionKey = new PartitionKey(categoryId)
            });

        var products = new List<Product>();

        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync(cancellationToken);
            products.AddRange(response);
        }

        return products;
    }

    public async Task CreateAsync(
        Product product,
        CancellationToken cancellationToken = default)
    {
        await Container.CreateItemAsync(
            product,
            new PartitionKey(product.CategoryId),
            cancellationToken: cancellationToken);
    }
}
