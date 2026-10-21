using WidgetStore.Application.Reviews.Models;

namespace WidgetStore.Application.Abstractions;

public interface IReviewRepository
{
    Task CreateAsync(
        Review review,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Review>> GetByProductAsync(
        string productId,
        CancellationToken cancellationToken = default);
}
