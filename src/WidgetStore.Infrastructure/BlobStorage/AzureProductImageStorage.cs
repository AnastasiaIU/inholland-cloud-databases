using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Products.Models;

namespace WidgetStore.Infrastructure.BlobStorage;

public sealed class AzureProductImageStorage(
    BlobServiceClient blobServiceClient,
    BlobStorageSettings settings)
    : IProductImageStorage
{
    public async Task<ProductImage> UploadAsync(
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        var containerClient =
            blobServiceClient.GetBlobContainerClient(
                settings.ProductImagesContainerName);

        await containerClient.CreateIfNotExistsAsync(
            cancellationToken: cancellationToken);

        var extension = Path.GetExtension(fileName)
            .ToLowerInvariant();

        var blobName =
            $"products/{Guid.NewGuid():N}{extension}";

        var blobClient =
            containerClient.GetBlobClient(blobName);

        await blobClient.UploadAsync(
            content,
            new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = contentType
                }
            },
            cancellationToken);

        return new ProductImage(
            BlobName: blobName,
            Url: blobClient.Uri.ToString());
    }
}
