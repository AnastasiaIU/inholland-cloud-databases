using Moq;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Orders.Commands;
using WidgetStore.Application.Orders.Models;

namespace WidgetStore.Tests.Orders;

public sealed class MarkOrderAsShippedCommandHandlerTests
{
    [Fact]
    public async Task Handle_ValidShippingDate_CalculatesTimeAndUsesEtag()
    {
        // Arrange
        var repository =
            new Mock<IOrderRepository>();

        var orderDate = new DateTimeOffset(
            2026,
            10,
            20,
            8,
            0,
            0,
            TimeSpan.Zero);

        var shippingDate = orderDate.AddHours(26.5);

        var order = CreateOrder(
            status: "Processed",
            orderDate: orderDate,
            etag: "\"version-1\"");

        repository
            .Setup(value => value.GetByIdAsync(
                "customer-1",
                "order-1",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        repository
            .Setup(value => value.MarkAsShippedAsync(
                "customer-1",
                "order-1",
                "\"version-1\"",
                shippingDate,
                26.5,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Order
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                Status = "Shipped",
                OrderDate = order.OrderDate,
                ShippingDate = shippingDate,
                ProcessingTimeHours = 26.5,
                Items = order.Items,
                TotalPrice = order.TotalPrice,
                SourceMessageId = order.SourceMessageId,
                ETag = "\"version-2\""
            });

        var handler =
            new MarkOrderAsShippedCommandHandler(
                repository.Object);

        var command = new MarkOrderAsShippedCommand(
            "customer-1",
            "order-1",
            shippingDate);

        // Act
        var result = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Shipped", result.Status);
        Assert.Equal(26.5, result.ProcessingTimeHours);

        repository.Verify(
            value => value.MarkAsShippedAsync(
                "customer-1",
                "order-1",
                "\"version-1\"",
                shippingDate,
                26.5,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_ShippingDateBeforeOrderDate_ThrowsArgumentException()
    {
        // Arrange
        var repository =
            new Mock<IOrderRepository>();

        var orderDate = new DateTimeOffset(
            2026,
            10,
            20,
            8,
            0,
            0,
            TimeSpan.Zero);

        var order = CreateOrder(
            status: "Processed",
            orderDate: orderDate,
            etag: "\"version-1\"");

        repository
            .Setup(value => value.GetByIdAsync(
                "customer-1",
                "order-1",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var handler =
            new MarkOrderAsShippedCommandHandler(
                repository.Object);

        var command = new MarkOrderAsShippedCommand(
            "customer-1",
            "order-1",
            orderDate.AddMinutes(-1));

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => handler.Handle(
                command,
                CancellationToken.None));

        // Assert
        Assert.Equal(
            "Shipping date cannot be earlier than the order date.",
            exception.Message);

        repository.Verify(
            value => value.MarkAsShippedAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<DateTimeOffset>(),
                It.IsAny<double>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_OrderAlreadyShipped_DoesNotPatchAgain()
    {
        // Arrange
        var repository =
            new Mock<IOrderRepository>();

        var orderDate = DateTimeOffset.UtcNow.AddHours(-4);

        var order = CreateOrder(
            status: "Shipped",
            orderDate: orderDate,
            etag: "\"version-2\"");

        order.ShippingDate = orderDate.AddHours(2);
        order.ProcessingTimeHours = 2;

        repository
            .Setup(value => value.GetByIdAsync(
                "customer-1",
                "order-1",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var handler =
            new MarkOrderAsShippedCommandHandler(
                repository.Object);

        // Act
        var result = await handler.Handle(
            new MarkOrderAsShippedCommand(
                "customer-1",
                "order-1",
                DateTimeOffset.UtcNow),
            CancellationToken.None);

        // Assert
        Assert.Same(order, result);

        repository.Verify(
            value => value.MarkAsShippedAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<DateTimeOffset>(),
                It.IsAny<double>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private static Order CreateOrder(
        string status,
        DateTimeOffset orderDate,
        string etag)
    {
        return new Order
        {
            Id = "order-1",
            CustomerId = "customer-1",
            Status = status,
            OrderDate = orderDate,
            ShippingDate = null,
            ProcessingTimeHours = null,
            Items =
            [
                new OrderItem
                {
                    ProductId = "product-1",
                    CategoryId = "widgets",
                    ProductName = "Blue Widget",
                    UnitPrice = 19.95m,
                    Quantity = 2
                }
            ],
            TotalPrice = 39.90m,
            SourceMessageId = "message-1",
            ETag = etag
        };
    }
}
