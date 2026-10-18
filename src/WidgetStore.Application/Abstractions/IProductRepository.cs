using WidgetStore.Application.Products.Models;

namespace WidgetStore.Application.Abstractions;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(
        string categoryId,
        string productId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Product>> GetByCategoryAsync(
        string categoryId,
        CancellationToken cancellationToken = default);

    Task CreateAsync(
        Product product,
        CancellationToken cancellationToken = default);
}
