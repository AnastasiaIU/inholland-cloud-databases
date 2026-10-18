using MediatR;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Products.Models;

namespace WidgetStore.Application.Products.Commands;

public sealed class CreateProductCommandHandler(
    IProductRepository productRepository)
    : IRequestHandler<CreateProductCommand, Product>
{
    public async Task<Product> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.CategoryId))
        {
            throw new ArgumentException("Category ID is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("Product name is required.");
        }

        if (request.Price < 0)
        {
            throw new ArgumentException("Product price cannot be negative.");
        }

        var product = new Product
        {
            Id = $"product-{Guid.NewGuid():N}",
            CategoryId = request.CategoryId.Trim().ToLowerInvariant(),
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            Price = request.Price,
            ImageBlobName = request.ImageBlobName,
            IsAvailable = request.IsAvailable
        };

        await productRepository.CreateAsync(product, cancellationToken);

        return product;
    }
}
