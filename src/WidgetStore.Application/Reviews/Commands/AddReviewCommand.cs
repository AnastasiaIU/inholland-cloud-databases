using MediatR;
using WidgetStore.Application.Reviews.Models;

namespace WidgetStore.Application.Reviews.Commands;

public sealed record AddReviewCommand(
    string ProductId,
    string CategoryId,
    string Text) : IRequest<Review>;
