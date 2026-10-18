using MediatR;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Products.Models;

namespace WidgetStore.Application.Products.Queries;

public sealed class GetProductsByCategoryQueryHandler(
    IProductRepository productRepository)
    : IRequestHandler<GetProductsByCategoryQuery, IReadOnlyList<Product>>
{
    public Task<IReadOnlyList<Product>> Handle(
        GetProductsByCategoryQuery request,
        CancellationToken cancellationToken)
    {
        return productRepository.GetByCategoryAsync(
            request.CategoryId,
            cancellationToken);
    }
}
