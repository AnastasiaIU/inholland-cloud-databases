namespace WidgetStore.Api.Contracts.Orders;

public sealed record PlaceOrderItemRequest(
    string ProductId,
    string CategoryId,
    int Quantity);

public sealed record PlaceOrderRequest(
    IReadOnlyList<PlaceOrderItemRequest> Items);
