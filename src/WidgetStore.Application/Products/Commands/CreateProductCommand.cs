using MediatR;
using WidgetStore.Application.Products.Models;

namespace WidgetStore.Application.Products.Commands;

public sealed record CreateProductCommand(
    string CategoryId,
    string Name,
    string Description,
    decimal Price,
    string? ImageBlobName,
    bool IsAvailable = true) : IRequest<Product>;
