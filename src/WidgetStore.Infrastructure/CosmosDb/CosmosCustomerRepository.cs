using System.Net;
using Microsoft.Azure.Cosmos;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Customers.Models;

namespace WidgetStore.Infrastructure.CosmosDb;

public sealed class CosmosCustomerRepository(
    CosmosClient cosmosClient,
    CosmosDbSettings settings) : ICustomerRepository
{
    private Container Container =>
        cosmosClient.GetContainer(
            settings.DatabaseName,
            settings.CustomersContainerName);

    public async Task<Customer?> GetByIdAsync(
        string customerId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await Container.ReadItemAsync<Customer>(
                customerId,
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

    public async Task CreateAsync(
        Customer customer,
        CancellationToken cancellationToken = default)
    {
        await Container.CreateItemAsync(
            customer,
            new PartitionKey(customer.Id),
            cancellationToken: cancellationToken);
    }
}
