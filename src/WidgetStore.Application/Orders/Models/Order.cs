using Newtonsoft.Json;

namespace WidgetStore.Application.Orders.Models;

public sealed class Order
{
    [JsonProperty("id")]
    public required string Id { get; init; }

    [JsonProperty("customerId")]
    public required string CustomerId { get; init; }

    [JsonProperty("status")]
    public required string Status { get; set; }

    [JsonProperty("orderDate")]
    public required DateTimeOffset OrderDate { get; init; }

    [JsonProperty("shippingDate")]
    public DateTimeOffset? ShippingDate { get; set; }

    [JsonProperty("processingTimeHours")]
    public double? ProcessingTimeHours { get; set; }

    [JsonProperty("items")]
    public required IReadOnlyList<OrderItem> Items { get; init; }

    [JsonProperty("totalPrice")]
    public required decimal TotalPrice { get; init; }

    [JsonProperty("sourceMessageId")]
    public required string SourceMessageId { get; init; }

    [JsonProperty("_etag")]
    [System.Text.Json.Serialization.JsonIgnore]
    public string? ETag { get; set; }
}
