using MediatR;

namespace WidgetStore.Application.Orders.Commands;

public sealed record PlaceOrderItem(
    string ProductId,
    string CategoryId,
    int Quantity);

public sealed record PlaceOrderCommand(
    string CustomerId,
    IReadOnlyList<PlaceOrderItem> Items) : IRequest<string>;
