using MediatR;
using WidgetStore.Application.Products.Models;

namespace WidgetStore.Application.Products.Queries;

public sealed record GetProductQuery(
    string CategoryId,
    string ProductId) : IRequest<Product?>;
