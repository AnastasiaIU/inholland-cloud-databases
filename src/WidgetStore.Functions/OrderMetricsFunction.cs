using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using WidgetStore.Application.Abstractions;

namespace WidgetStore.Functions;

public sealed class OrderMetricsFunction(
    IOrderRepository orderRepository,
    ILogger<OrderMetricsFunction> logger)
{
    [Function(nameof(OrderMetricsFunction))]
    public async Task Run(
        [TimerTrigger("%OrderMetricsSchedule%")]
        TimerInfo timerInfo,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Order metrics calculation started at {StartedAt}.",
            DateTimeOffset.UtcNow);

        var metrics =
            await orderRepository.GetProcessingMetricsAsync(
                cancellationToken);

        if (metrics.ShippedOrderCount == 0)
        {
            logger.LogInformation(
                "No shipped orders were found.");

            return;
        }

        logger.LogInformation(
            """
            Order-processing metrics:
            Shipped orders: {ShippedOrderCount}
            Average processing time: {AverageHours:F2} hours
            Minimum processing time: {MinimumHours:F2} hours
            Maximum processing time: {MaximumHours:F2} hours
            """,
            metrics.ShippedOrderCount,
            metrics.AverageProcessingTimeHours,
            metrics.MinimumProcessingTimeHours,
            metrics.MaximumProcessingTimeHours);

        if (timerInfo.ScheduleStatus is not null)
        {
            logger.LogInformation(
                "Next metrics calculation: {NextRun}.",
                timerInfo.ScheduleStatus.Next);
        }
    }
}
