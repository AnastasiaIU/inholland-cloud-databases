using Newtonsoft.Json;

namespace WidgetStore.Application.Products.Models;

public sealed class Product
{
    [JsonProperty("id")]
    public required string Id { get; init; }

    [JsonProperty("categoryId")]
    public required string CategoryId { get; init; }

    [JsonProperty("name")]
    public required string Name { get; set; }

    [JsonProperty("description")]
    public required string Description { get; set; }

    [JsonProperty("price")]
    public required decimal Price { get; set; }

    [JsonProperty("imageBlobName")]
    public string? ImageBlobName { get; set; }

    [JsonProperty("isAvailable")]
    public bool IsAvailable { get; set; } = true;
}
