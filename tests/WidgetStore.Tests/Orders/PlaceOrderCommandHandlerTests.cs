using Moq;
using WidgetStore.Application.Abstractions;
using WidgetStore.Application.Customers.Models;
using WidgetStore.Application.Orders.Commands;
using WidgetStore.Application.Orders.Models;
using WidgetStore.Application.Products.Models;

namespace WidgetStore.Tests.Orders;

public sealed class PlaceOrderCommandHandlerTests
{
    [Fact]
    public async Task Handle_ValidOrder_SendsMessageWithTrustedProductPrice()
    {
        // Arrange
        var productRepository =
            new Mock<IProductRepository>();

        var customerRepository =
            new Mock<ICustomerRepository>();

        var orderQueue =
            new Mock<IOrderQueue>();

        var product = new Product
        {
            Id = "product-1",
            CategoryId = "widgets",
            Name = "Blue Widget",
            Description = "A durable steel widget",
            Price = 19.95m,
            ImageBlobName = null,
            IsAvailable = true
        };

        var customer = new Customer
        {
            Id = "customer-1",
            Name = "Anna Smith",
            Email = "anna@example.com",
            Address = new Address
            {
                Street = "Example Street 10",
                City = "Haarlem",
                PostalCode = "2000 AA",
                Country = "NL"
            }
        };

        productRepository
            .Setup(repository => repository.GetByIdAsync(
                "widgets",
                "product-1",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        customerRepository
            .Setup(repository => repository.GetByIdAsync(
                "customer-1",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        PlaceOrderMessage? sentMessage = null;

        orderQueue
            .Setup(queue => queue.SendAsync(
                It.IsAny<PlaceOrderMessage>(),
                It.IsAny<CancellationToken>()))
            .Callback<PlaceOrderMessage, CancellationToken>(
                (message, _) => sentMessage = message)
            .Returns(Task.CompletedTask);

        var handler = new PlaceOrderCommandHandler(
            productRepository.Object,
            customerRepository.Object,
            orderQueue.Object);

        var command = new PlaceOrderCommand(
            "customer-1",
            [
                new PlaceOrderItem(
                    ProductId: "product-1",
                    CategoryId: "widgets",
                    Quantity: 2)
            ]);

        // Act
        var orderId = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        Assert.StartsWith("order-", orderId);

        Assert.NotNull(sentMessage);
        Assert.Equal(orderId, sentMessage.OrderId);
        Assert.Equal("customer-1", sentMessage.CustomerId);
        Assert.Equal(39.90m, sentMessage.TotalPrice);

        var sentItem = Assert.Single(sentMessage.Items);

        Assert.Equal("product-1", sentItem.ProductId);
        Assert.Equal("Blue Widget", sentItem.ProductName);
        Assert.Equal(19.95m, sentItem.UnitPrice);
        Assert.Equal(2, sentItem.Quantity);

        orderQueue.Verify(
            queue => queue.SendAsync(
                It.IsAny<PlaceOrderMessage>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_QuantityIsZero_ThrowsArgumentException()
    {
        // Arrange
        var productRepository =
            new Mock<IProductRepository>();

        var customerRepository =
            new Mock<ICustomerRepository>();

        var orderQueue =
            new Mock<IOrderQueue>();

        var customer = new Customer
        {
            Id = "customer-1",
            Name = "Anna Smith",
            Email = "anna@example.com",
            Address = new Address
            {
                Street = "Example Street 10",
                City = "Haarlem",
                PostalCode = "2000 AA",
                Country = "NL"
            }
        };

        customerRepository
            .Setup(repository => repository.GetByIdAsync(
                "customer-1",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        var handler = new PlaceOrderCommandHandler(
            productRepository.Object,
            customerRepository.Object,
            orderQueue.Object);

        var command = new PlaceOrderCommand(
            "customer-1",
            [
                new PlaceOrderItem(
                    ProductId: "product-1",
                    CategoryId: "widgets",
                    Quantity: 0)
            ]);

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => handler.Handle(
                command,
                CancellationToken.None));

        // Assert
        Assert.Equal(
            "Product quantity must be greater than zero.",
            exception.Message);

        orderQueue.Verify(
            queue => queue.SendAsync(
                It.IsAny<PlaceOrderMessage>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_CustomerDoesNotExist_DoesNotSendMessage()
    {
        // Arrange
        var productRepository =
            new Mock<IProductRepository>();

        var customerRepository =
            new Mock<ICustomerRepository>();

        var orderQueue =
            new Mock<IOrderQueue>();

        customerRepository
            .Setup(repository => repository.GetByIdAsync(
                "customer-missing",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        var handler = new PlaceOrderCommandHandler(
            productRepository.Object,
            customerRepository.Object,
            orderQueue.Object);

        var command = new PlaceOrderCommand(
            "customer-missing",
            [
                new PlaceOrderItem(
                    ProductId: "product-1",
                    CategoryId: "widgets",
                    Quantity: 1)
            ]);

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => handler.Handle(
                command,
                CancellationToken.None));

        // Assert
        Assert.Contains(
            "Customer 'customer-missing' was not found.",
            exception.Message);

        productRepository.Verify(
            repository => repository.GetByIdAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        orderQueue.Verify(
            queue => queue.SendAsync(
                It.IsAny<PlaceOrderMessage>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
