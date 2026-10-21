using MediatR;
using WidgetStore.Application.Orders.Models;

namespace WidgetStore.Application.Orders.Commands;

public sealed record MarkOrderAsShippedCommand(
    string CustomerId,
    string OrderId,
    DateTimeOffset ShippingDate) : IRequest<Order?>;
