using MediatR;
using Microsoft.AspNetCore.Mvc;
using WidgetStore.Application.Products.Commands;
using WidgetStore.Application.Products.Queries;
using WidgetStore.Api.Contracts.Products;

namespace WidgetStore.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class ProductsController(IMediator mediator) : ControllerBase
{
    [HttpPost("products")]
    public async Task<IActionResult> CreateProduct(
        CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var product = await mediator.Send(
                new CreateProductCommand(
                    request.CategoryId,
                    request.Name,
                    request.Description,
                    request.Price,
                    request.ImageBlobName,
                    request.IsAvailable),
                cancellationToken);

            return CreatedAtAction(
                nameof(GetProduct),
                new
                {
                    categoryId = product.CategoryId,
                    productId = product.Id
                },
                product);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                error = exception.Message
            });
        }
    }

    [HttpGet("categories/{categoryId}/products")]
    public async Task<IActionResult> GetProductsByCategory(
        string categoryId,
        CancellationToken cancellationToken)
    {
        var products = await mediator.Send(
            new GetProductsByCategoryQuery(categoryId),
            cancellationToken);

        return Ok(products);
    }

    [HttpGet("categories/{categoryId}/products/{productId}")]
    public async Task<IActionResult> GetProduct(
        string categoryId,
        string productId,
        CancellationToken cancellationToken)
    {
        var product = await mediator.Send(
            new GetProductQuery(categoryId, productId),
            cancellationToken);

        return product is null
            ? NotFound()
            : Ok(product);
    }

    [HttpPost("product-images")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadProductImage(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        try
        {
            await using var stream =
                file.OpenReadStream();

            var image = await mediator.Send(
                new UploadProductImageCommand(
                    stream,
                    file.FileName,
                    file.ContentType,
                    file.Length),
                cancellationToken);

            return Created(
                image.Url,
                image);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                error = exception.Message
            });
        }
    }
}
