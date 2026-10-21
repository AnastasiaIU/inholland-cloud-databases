using Newtonsoft.Json;

namespace WidgetStore.Application.Customers.Models;

public sealed class Customer
{
    [JsonProperty("id")]
    public required string Id { get; init; }

    [JsonProperty("name")]
    public required string Name { get; set; }

    [JsonProperty("email")]
    public required string Email { get; set; }

    [JsonProperty("address")]
    public required Address Address { get; set; }

    [JsonProperty("_etag")]
    [System.Text.Json.Serialization.JsonIgnore]
    public string? ETag { get; set; }
}
