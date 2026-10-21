using MediatR;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Orders.Models;

namespace WidgetStore.Application.Orders.Queries;

public sealed class GetCustomerOrdersQueryHandler(
    IOrderRepository orderRepository)
    : IRequestHandler<GetCustomerOrdersQuery, IReadOnlyList<Order>>
{
    public Task<IReadOnlyList<Order>> Handle(
        GetCustomerOrdersQuery request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerId))
        {
            throw new ArgumentException(
                "Customer ID is required.");
        }

        return orderRepository.GetByCustomerAsync(
            request.CustomerId,
            cancellationToken);
    }
}
