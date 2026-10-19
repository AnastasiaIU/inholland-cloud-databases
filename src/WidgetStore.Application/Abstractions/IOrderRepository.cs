using WidgetStore.Application.Orders.Models;

namespace WidgetStore.Application.Abstractions;

public interface IOrderRepository
{
    Task<bool> TryCreateAsync(
        Order order,
        CancellationToken cancellationToken = default);

    Task<Order?> GetByIdAsync(
        string customerId,
        string orderId,
        CancellationToken cancellationToken = default);
}
