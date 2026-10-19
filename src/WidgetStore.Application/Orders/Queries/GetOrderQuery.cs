using MediatR;
using WidgetStore.Application.Orders.Models;

namespace WidgetStore.Application.Orders.Queries;

public sealed record GetOrderQuery(
    string CustomerId,
    string OrderId) : IRequest<Order?>;
