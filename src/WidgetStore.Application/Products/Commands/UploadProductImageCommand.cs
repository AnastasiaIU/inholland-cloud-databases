using MediatR;
using WidgetStore.Application.Products.Models;

namespace WidgetStore.Application.Products.Commands;

public sealed record UploadProductImageCommand(
    Stream Content,
    string FileName,
    string ContentType,
    long Length) : IRequest<ProductImage>;
