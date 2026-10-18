using Newtonsoft.Json;

namespace WidgetStore.Application.Orders.Models;

public sealed class OrderItem
{
    [JsonProperty("productId")]
    public required string ProductId { get; init; }

    [JsonProperty("categoryId")]
    public required string CategoryId { get; init; }

    [JsonProperty("productName")]
    public required string ProductName { get; init; }

    [JsonProperty("unitPrice")]
    public required decimal UnitPrice { get; init; }

    [JsonProperty("quantity")]
    public required int Quantity { get; init; }
}
