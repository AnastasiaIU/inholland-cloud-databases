using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WidgetStore.Application.Abstractions;
using WidgetStore.Infrastructure.CosmosDb;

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

        services.AddSingleton<CosmosDbInitializer>();

        return services;
    }
}
