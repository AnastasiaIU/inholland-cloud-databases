using Newtonsoft.Json;

namespace WidgetStore.Application.Reviews.Models;

public sealed class Review
{
    [JsonProperty("id")]
    public required string Id { get; init; }

    [JsonProperty("productId")]
    public required string ProductId { get; init; }

    [JsonProperty("text")]
    public required string Text { get; init; }

    [JsonProperty("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }
}
