using MediatR;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Customers.Models;

namespace WidgetStore.Application.Customers.Commands;

public sealed class CreateCustomerCommandHandler(
    ICustomerRepository customerRepository)
    : IRequestHandler<CreateCustomerCommand, Customer>
{
    public async Task<Customer> Handle(
        CreateCustomerCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException(
                "Customer name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            throw new ArgumentException(
                "Customer email is required.");
        }

        if (!request.Email.Contains('@'))
        {
            throw new ArgumentException(
                "Customer email is not valid.");
        }

        if (string.IsNullOrWhiteSpace(request.Street) ||
            string.IsNullOrWhiteSpace(request.City) ||
            string.IsNullOrWhiteSpace(request.PostalCode) ||
            string.IsNullOrWhiteSpace(request.Country))
        {
            throw new ArgumentException(
                "A complete customer address is required.");
        }

        var customer = new Customer
        {
            Id = $"customer-{Guid.NewGuid():N}",
            Name = request.Name.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            Address = new Address
            {
                Street = request.Street.Trim(),
                City = request.City.Trim(),
                PostalCode = request.PostalCode.Trim(),
                Country = request.Country.Trim().ToUpperInvariant()
            }
        };

        await customerRepository.CreateAsync(
            customer,
            cancellationToken);

        return customer;
    }
}
