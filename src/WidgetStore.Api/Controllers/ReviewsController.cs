using MediatR;
using Microsoft.AspNetCore.Mvc;
using WidgetStore.Api.Contracts.Reviews;
using WidgetStore.Application.Reviews.Commands;
using WidgetStore.Application.Reviews.Queries;

namespace WidgetStore.Api.Controllers;

[ApiController]
[Route("api/products/{productId}/reviews")]
public sealed class ReviewsController(
    IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> AddReview(
        string productId,
        AddReviewRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var review = await mediator.Send(
                new AddReviewCommand(
                    productId,
                    request.CategoryId,
                    request.Text),
                cancellationToken);

            return CreatedAtAction(
                nameof(GetProductReviews),
                new
                {
                    productId
                },
                review);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                error = exception.Message
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetProductReviews(
        string productId,
        CancellationToken cancellationToken)
    {
        try
        {
            var reviews = await mediator.Send(
                new GetProductReviewsQuery(productId),
                cancellationToken);

            return Ok(reviews);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                error = exception.Message
            });
        }
    }
}
