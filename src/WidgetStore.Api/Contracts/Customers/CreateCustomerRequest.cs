namespace WidgetStore.Api.Contracts.Customers;

public sealed record CreateCustomerRequest(
    string Name,
    string Email,
    CustomerAddressRequest Address);

public sealed record CustomerAddressRequest(
    string Street,
    string City,
    string PostalCode,
    string Country);
