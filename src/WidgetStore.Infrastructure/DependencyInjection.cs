using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WidgetStore.Application.Abstractions;
using WidgetStore.Infrastructure.BlobStorage;
using WidgetStore.Infrastructure.CosmosDb;
using WidgetStore.Infrastructure.QueueStorage;

namespace WidgetStore.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration
            .GetSection(CosmosDbSettings.SectionName)
            .Get<CosmosDbSettings>()
            ?? throw new InvalidOperationException(
                "Cosmos DB configuration is missing.");

        services.AddSingleton(settings);

        services.AddSingleton(_ =>
        {
            var options = new CosmosClientOptions
            {
                ConnectionMode = ConnectionMode.Gateway
            };

            return new CosmosClient(
                settings.Endpoint,
                settings.Key,
                options);
        });

        services.AddScoped<IProductRepository, CosmosProductRepository>();
        services.AddScoped<IOrderRepository, CosmosOrderRepository>();
        services.AddScoped<ICustomerRepository, CosmosCustomerRepository>();
        services.AddScoped<IReviewRepository, CosmosReviewRepository>();

        services.AddSingleton<CosmosDbInitializer>();

        var queueSettings = configuration
            .GetSection(QueueStorageSettings.SectionName)
            .Get<QueueStorageSettings>()
            ?? throw new InvalidOperationException(
                "Queue Storage configuration is missing.");

        services.AddSingleton(queueSettings);

        services.AddSingleton(_ =>
        {
            var options = new QueueClientOptions
            {
                MessageEncoding = QueueMessageEncoding.Base64
            };

            return new QueueServiceClient(
                queueSettings.ConnectionString,
                options);
        });

        services.AddScoped<IOrderQueue, AzureOrderQueue>();

        var blobSettings = configuration
            .GetSection(BlobStorageSettings.SectionName)
            .Get<BlobStorageSettings>()
            ?? throw new InvalidOperationException(
                "Blob Storage configuration is missing.");

        services.AddSingleton(blobSettings);

        services.AddSingleton(_ =>
            new BlobServiceClient(
                blobSettings.ConnectionString));

        services.AddScoped<IProductImageStorage, AzureProductImageStorage>();

        return services;
    }
}
