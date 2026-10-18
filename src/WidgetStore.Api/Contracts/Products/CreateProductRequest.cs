namespace WidgetStore.Api.Contracts.Products;

public sealed record CreateProductRequest(
    string CategoryId,
    string Name,
    string Description,
    decimal Price,
    string? ImageBlobName,
    bool IsAvailable = true);
