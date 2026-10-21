namespace WidgetStore.Application.Orders.Models;

public sealed record OrderProcessingMetrics(
    int ShippedOrderCount,
    double AverageProcessingTimeHours,
    double MinimumProcessingTimeHours,
    double MaximumProcessingTimeHours);
