using MediatR;
using WidgetStore.Application.Customers.Models;

namespace WidgetStore.Application.Customers.Queries;

public sealed record GetCustomerQuery(
    string CustomerId) : IRequest<Customer?>;
