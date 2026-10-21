using MediatR;
using WidgetStore.Application.Customers.Models;

namespace WidgetStore.Application.Customers.Commands;

public sealed record CreateCustomerCommand(
    string Name,
    string Email,
    string Street,
    string City,
    string PostalCode,
    string Country) : IRequest<Customer>;
