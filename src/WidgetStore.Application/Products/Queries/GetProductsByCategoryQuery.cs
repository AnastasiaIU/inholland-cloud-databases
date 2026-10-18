using MediatR;
using WidgetStore.Application.Products.Models;

namespace WidgetStore.Application.Products.Queries;

public sealed record GetProductsByCategoryQuery(
    string CategoryId) : IRequest<IReadOnlyList<Product>>;
