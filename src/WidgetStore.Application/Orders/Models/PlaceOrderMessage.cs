using Newtonsoft.Json;

namespace WidgetStore.Application.Orders.Models;

public sealed class PlaceOrderMessage
{
    [JsonProperty("messageId")]
    public required string MessageId { get; init; }

    [JsonProperty("orderId")]
    public required string OrderId { get; init; }

    [JsonProperty("customerId")]
    public required string CustomerId { get; init; }

    [JsonProperty("orderDate")]
    public required DateTimeOffset OrderDate { get; init; }

    [JsonProperty("items")]
    public required IReadOnlyList<OrderItem> Items { get; init; }

    [JsonProperty("totalPrice")]
    public required decimal TotalPrice { get; init; }
}
