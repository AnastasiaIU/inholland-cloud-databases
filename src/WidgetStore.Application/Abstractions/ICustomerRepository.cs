using WidgetStore.Application.Customers.Models;

namespace WidgetStore.Application.Abstractions;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(
        string customerId,
        CancellationToken cancellationToken = default);

    Task CreateAsync(
        Customer customer,
        CancellationToken cancellationToken = default);
}
