using MediatR;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Products.Models;

namespace WidgetStore.Application.Products.Commands;

public sealed class UploadProductImageCommandHandler(
    IProductImageStorage imageStorage)
    : IRequestHandler<
        UploadProductImageCommand,
        ProductImage>
{
    private const long MaximumFileSize =
        5 * 1024 * 1024;

    private static readonly HashSet<string>
        AllowedContentTypes =
        [
            "image/jpeg",
            "image/png",
            "image/webp"
        ];

    public Task<ProductImage> Handle(
        UploadProductImageCommand request,
        CancellationToken cancellationToken)
    {
        if (request.Length <= 0)
        {
            throw new ArgumentException(
                "An image file is required.");
        }

        if (request.Length > MaximumFileSize)
        {
            throw new ArgumentException(
                "Product images cannot exceed 5 MB.");
        }

        if (!AllowedContentTypes.Contains(
                request.ContentType.ToLowerInvariant()))
        {
            throw new ArgumentException(
                "Only JPEG, PNG and WebP images are allowed.");
        }

        return imageStorage.UploadAsync(
            request.Content,
            request.FileName,
            request.ContentType,
            cancellationToken);
    }
}
