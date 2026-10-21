namespace WidgetStore.Api.Contracts.Customers;

public sealed record SharedCustomerInformationResponse(
    string CustomerId,
    string Name,
    string Email);
