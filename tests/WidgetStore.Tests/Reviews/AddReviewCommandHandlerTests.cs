using Moq;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Products.Models;
using WidgetStore.Application.Reviews.Commands;
using WidgetStore.Application.Reviews.Models;

namespace WidgetStore.Tests.Reviews;

public sealed class AddReviewCommandHandlerTests
{
    [Fact]
    public async Task Handle_ExistingProduct_CreatesAnonymousReview()
    {
        // Arrange
        var productRepository =
            new Mock<IProductRepository>();

        var reviewRepository =
            new Mock<IReviewRepository>();

        var product = new Product
        {
            Id = "product-1",
            CategoryId = "widgets",
            Name = "Blue Widget",
            Description = "A durable widget",
            Price = 19.95m,
            ImageBlobName = null,
            IsAvailable = true
        };

        productRepository
            .Setup(repository => repository.GetByIdAsync(
                "widgets",
                "product-1",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        Review? createdReview = null;

        reviewRepository
            .Setup(repository => repository.CreateAsync(
                It.IsAny<Review>(),
                It.IsAny<CancellationToken>()))
            .Callback<Review, CancellationToken>(
                (review, _) => createdReview = review)
            .Returns(Task.CompletedTask);

        var handler = new AddReviewCommandHandler(
            productRepository.Object,
            reviewRepository.Object);

        // Act
        var result = await handler.Handle(
            new AddReviewCommand(
                "product-1",
                "widgets",
                "  A useful widget.  "),
            CancellationToken.None);

        // Assert
        Assert.NotNull(createdReview);
        Assert.Equal("product-1", result.ProductId);
        Assert.Equal("A useful widget.", result.Text);
        Assert.StartsWith("review-", result.Id);

        reviewRepository.Verify(
            repository => repository.CreateAsync(
                It.IsAny<Review>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_ProductDoesNotExist_DoesNotCreateReview()
    {
        // Arrange
        var productRepository =
            new Mock<IProductRepository>();

        var reviewRepository =
            new Mock<IReviewRepository>();

        productRepository
            .Setup(repository => repository.GetByIdAsync(
                "widgets",
                "product-missing",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var handler = new AddReviewCommandHandler(
            productRepository.Object,
            reviewRepository.Object);

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => handler.Handle(
                new AddReviewCommand(
                    "product-missing",
                    "widgets",
                    "Review text"),
                CancellationToken.None));

        // Assert
        Assert.Equal(
            "Product 'product-missing' was not found.",
            exception.Message);

        reviewRepository.Verify(
            repository => repository.CreateAsync(
                It.IsAny<Review>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
