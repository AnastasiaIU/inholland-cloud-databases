namespace WidgetStore.Application.Common;

public sealed class ConcurrencyException(string message)
    : Exception(message);
