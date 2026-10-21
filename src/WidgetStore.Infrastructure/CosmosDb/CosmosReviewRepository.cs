using Microsoft.Azure.Cosmos;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Reviews.Models;

namespace WidgetStore.Infrastructure.CosmosDb;

public sealed class CosmosReviewRepository(
    CosmosClient cosmosClient,
    CosmosDbSettings settings) : IReviewRepository
{
    private Container Container =>
        cosmosClient.GetContainer(
            settings.DatabaseName,
            settings.ReviewsContainerName);

    public async Task CreateAsync(
        Review review,
        CancellationToken cancellationToken = default)
    {
        await Container.CreateItemAsync(
            review,
            new PartitionKey(review.ProductId),
            cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<Review>> GetByProductAsync(
        string productId,
        CancellationToken cancellationToken = default)
    {
        var query = new QueryDefinition(
                """
                SELECT *
                FROM reviews r
                WHERE r.productId = @productId
                ORDER BY r.createdAt DESC
                """)
            .WithParameter("@productId", productId);

        using var iterator =
            Container.GetItemQueryIterator<Review>(
                query,
                requestOptions: new QueryRequestOptions
                {
                    PartitionKey = new PartitionKey(productId)
                });

        var reviews = new List<Review>();

        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync(
                cancellationToken);

            reviews.AddRange(response);
        }

        return reviews;
    }
}
