using MediatR;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Reviews.Models;

namespace WidgetStore.Application.Reviews.Queries;

public sealed class GetProductReviewsQueryHandler(
    IReviewRepository reviewRepository)
    : IRequestHandler<GetProductReviewsQuery, IReadOnlyList<Review>>
{
    public Task<IReadOnlyList<Review>> Handle(
        GetProductReviewsQuery request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.ProductId))
        {
            throw new ArgumentException(
                "Product ID is required.");
        }

        return reviewRepository.GetByProductAsync(
            request.ProductId,
            cancellationToken);
    }
}
