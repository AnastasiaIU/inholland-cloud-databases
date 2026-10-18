namespace WidgetStore.Infrastructure.QueueStorage;

public sealed class QueueStorageSettings
{
    public const string SectionName = "QueueStorage";

    public required string ConnectionString { get; init; }

    public required string OrdersQueueName { get; init; }
}
