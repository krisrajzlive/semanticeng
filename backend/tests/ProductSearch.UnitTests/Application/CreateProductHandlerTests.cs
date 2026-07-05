using FluentAssertions;
using Moq;
using ProductSearch.Application.Products.Commands;
using ProductSearch.Domain.Entities;
using ProductSearch.Domain.Exceptions;
using ProductSearch.Domain.Repositories;
using ProductSearch.UnitTests.TestSupport;
using Xunit;

namespace ProductSearch.UnitTests.Application;

public class CreateProductHandlerTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task HandleAsync_WithNewSku_InsertsProductAndReturnsDto()
    {
        var repository = new Mock<IProductRepository>();
        repository.Setup(r => r.SkuExistsAsync("WM-001", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        Product? inserted = null;
        repository.Setup(r => r.InsertAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .Callback<Product, CancellationToken>((p, _) => inserted = p)
            .Returns(Task.CompletedTask);

        var handler = new CreateProductHandler(repository.Object, new FixedTimeProvider(Now));
        var command = new CreateProductCommand("Mouse", "A mouse", "Electronics", 19.99m, "WM-001", 100, new[] { "wireless" });

        var result = await handler.HandleAsync(command);

        result.Name.Should().Be("Mouse");
        result.Sku.Should().Be("WM-001");
        result.CreatedAt.Should().Be(Now.UtcDateTime);
        inserted.Should().NotBeNull();
        repository.Verify(r => r.InsertAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WithExistingSku_ThrowsDuplicateSkuExceptionAndDoesNotInsert()
    {
        var repository = new Mock<IProductRepository>();
        repository.Setup(r => r.SkuExistsAsync("WM-001", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = new CreateProductHandler(repository.Object, new FixedTimeProvider(Now));
        var command = new CreateProductCommand("Mouse", "A mouse", "Electronics", 19.99m, "WM-001", 100, null);

        var act = () => handler.HandleAsync(command);

        await act.Should().ThrowAsync<DuplicateSkuException>();
        repository.Verify(r => r.InsertAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
