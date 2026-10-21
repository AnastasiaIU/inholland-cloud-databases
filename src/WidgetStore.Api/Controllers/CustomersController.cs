using MediatR;
using Microsoft.AspNetCore.Mvc;
using WidgetStore.Api.Contracts.Customers;
using WidgetStore.Application.Customers.Commands;
using WidgetStore.Application.Customers.Queries;

namespace WidgetStore.Api.Controllers;

[ApiController]
[Route("api/customers")]
public sealed class CustomersController(
    IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateCustomer(
        CreateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var customer = await mediator.Send(
                new CreateCustomerCommand(
                    request.Name,
                    request.Email,
                    request.Address.Street,
                    request.Address.City,
                    request.Address.PostalCode,
                    request.Address.Country),
                cancellationToken);

            return CreatedAtAction(
                nameof(GetCustomer),
                new
                {
                    customerId = customer.Id
                },
                customer);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                error = exception.Message
            });
        }
    }

    [HttpGet("{customerId}")]
    public async Task<IActionResult> GetCustomer(
        string customerId,
        CancellationToken cancellationToken)
    {
        try
        {
            var customer = await mediator.Send(
                new GetCustomerQuery(customerId),
                cancellationToken);

            return customer is null
                ? NotFound()
                : Ok(customer);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                error = exception.Message
            });
        }
    }

    [HttpGet("{customerId}/shared-information")]
    public async Task<IActionResult> GetSharedInformation(
        string customerId,
        CancellationToken cancellationToken)
    {
        var customer = await mediator.Send(
            new GetCustomerQuery(customerId),
            cancellationToken);

        if (customer is null)
        {
            return NotFound();
        }

        return Ok(
            new SharedCustomerInformationResponse(
                customer.Id,
                customer.Name,
                customer.Email));
    }
}
