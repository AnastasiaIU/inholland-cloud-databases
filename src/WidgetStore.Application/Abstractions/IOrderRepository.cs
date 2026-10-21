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

    Task<Order?> MarkAsShippedAsync(
        string customerId,
        string orderId,
        string etag,
        DateTimeOffset shippingDate,
        double processingTimeHours,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Order>> GetByCustomerAsync(
        string customerId,
        CancellationToken cancellationToken = default);

    Task<OrderProcessingMetrics> GetProcessingMetricsAsync(
        CancellationToken cancellationToken = default);
}
