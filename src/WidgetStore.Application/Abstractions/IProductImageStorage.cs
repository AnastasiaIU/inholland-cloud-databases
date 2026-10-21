using WidgetStore.Application.Products.Models;

namespace WidgetStore.Application.Abstractions;

public interface IProductImageStorage
{
    Task<ProductImage> UploadAsync(
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default);
}
