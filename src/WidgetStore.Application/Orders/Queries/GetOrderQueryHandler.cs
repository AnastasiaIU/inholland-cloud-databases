using MediatR;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Orders.Models;

namespace WidgetStore.Application.Orders.Queries;

public sealed class GetOrderQueryHandler(
    IOrderRepository orderRepository)
    : IRequestHandler<GetOrderQuery, Order?>
{
    public Task<Order?> Handle(
        GetOrderQuery request,
        CancellationToken cancellationToken)
    {
        return orderRepository.GetByIdAsync(
            request.CustomerId,
            request.OrderId,
            cancellationToken);
    }
}
