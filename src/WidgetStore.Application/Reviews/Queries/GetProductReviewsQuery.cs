using MediatR;
using WidgetStore.Application.Reviews.Models;

namespace WidgetStore.Application.Reviews.Queries;

public sealed record GetProductReviewsQuery(
    string ProductId)
    : IRequest<IReadOnlyList<Review>>;
