namespace WidgetStore.Infrastructure.CosmosDb;

public sealed class CosmosDbSettings
{
    public const string SectionName = "CosmosDb";

    public required string Endpoint { get; init; }

    public required string Key { get; init; }

    public required string DatabaseName { get; init; }

    public required string ProductsContainerName { get; init; }

    public required string OrdersContainerName { get; init; }

    public required string CustomersContainerName { get; init; }

    public required string ReviewsContainerName { get; init; }
}
