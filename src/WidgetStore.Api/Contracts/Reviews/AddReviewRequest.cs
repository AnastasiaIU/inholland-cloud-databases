namespace WidgetStore.Api.Contracts.Reviews;

public sealed record AddReviewRequest(
    string CategoryId,
    string Text);
