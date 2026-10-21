using MediatR;
using WidgetStore.Application.Orders.Models;

namespace WidgetStore.Application.Orders.Queries;

public sealed record GetCustomerOrdersQuery(
    string CustomerId)
    : IRequest<IReadOnlyList<Order>>;
