using WidgetStore.Application.Orders.Models;

namespace WidgetStore.Application.Abstractions;

public interface IOrderQueue
{
    Task SendAsync(
        PlaceOrderMessage message,
        CancellationToken cancellationToken = default);
}
