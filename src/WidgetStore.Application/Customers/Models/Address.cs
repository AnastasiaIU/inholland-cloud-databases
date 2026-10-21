using Newtonsoft.Json;

namespace WidgetStore.Application.Customers.Models;

public sealed class Address
{
    [JsonProperty("street")]
    public required string Street { get; set; }

    [JsonProperty("city")]
    public required string City { get; set; }

    [JsonProperty("postalCode")]
    public required string PostalCode { get; set; }

    [JsonProperty("country")]
    public required string Country { get; set; }
}
