using MediatR;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Products.Models;

namespace WidgetStore.Application.Products.Queries;

public sealed class GetProductQueryHandler(
    IProductRepository productRepository)
    : IRequestHandler<GetProductQuery, Product?>
{
    public Task<Product?> Handle(
        GetProductQuery request,
        CancellationToken cancellationToken)
    {
        return productRepository.GetByIdAsync(
            request.CategoryId,
            request.ProductId,
            cancellationToken);
    }
}
