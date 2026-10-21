namespace WidgetStore.Api.Contracts.Orders;

public sealed record MarkOrderAsShippedRequest(
    DateTimeOffset ShippingDate);
