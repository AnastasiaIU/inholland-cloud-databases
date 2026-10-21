namespace WidgetStore.Infrastructure.BlobStorage;

public sealed class BlobStorageSettings
{
    public const string SectionName = "BlobStorage";

    public required string ConnectionString { get; init; }

    public required string ProductImagesContainerName { get; init; }
}
