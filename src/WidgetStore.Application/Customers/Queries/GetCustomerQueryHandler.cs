using MediatR;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Customers.Models;

namespace WidgetStore.Application.Customers.Queries;

public sealed class GetCustomerQueryHandler(
    ICustomerRepository customerRepository)
    : IRequestHandler<GetCustomerQuery, Customer?>
{
    public Task<Customer?> Handle(
        GetCustomerQuery request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerId))
        {
            throw new ArgumentException(
                "Customer ID is required.");
        }

        return customerRepository.GetByIdAsync(
            request.CustomerId,
            cancellationToken);
    }
}
