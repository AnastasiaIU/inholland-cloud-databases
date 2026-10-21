using MediatR;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Reviews.Models;

namespace WidgetStore.Application.Reviews.Commands;

public sealed class AddReviewCommandHandler(
    IProductRepository productRepository,
    IReviewRepository reviewRepository)
    : IRequestHandler<AddReviewCommand, Review>
{
    private const int MaximumReviewLength = 2000;

    public async Task<Review> Handle(
        AddReviewCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.ProductId))
        {
            throw new ArgumentException(
                "Product ID is required.");
        }

        if (string.IsNullOrWhiteSpace(request.CategoryId))
        {
            throw new ArgumentException(
                "Category ID is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Text))
        {
            throw new ArgumentException(
                "Review text is required.");
        }

        var reviewText = request.Text.Trim();

        if (reviewText.Length > MaximumReviewLength)
        {
            throw new ArgumentException(
                $"Review text cannot exceed "
                + $"{MaximumReviewLength} characters.");
        }

        var product = await productRepository.GetByIdAsync(
            request.CategoryId,
            request.ProductId,
            cancellationToken);

        if (product is null)
        {
            throw new ArgumentException(
                $"Product '{request.ProductId}' was not found.");
        }

        var review = new Review
        {
            Id = $"review-{Guid.NewGuid():N}",
            ProductId = product.Id,
            Text = reviewText,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await reviewRepository.CreateAsync(
            review,
            cancellationToken);

        return review;
    }
}
