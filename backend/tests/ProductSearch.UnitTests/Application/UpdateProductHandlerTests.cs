using FluentAssertions;
using Moq;
using ProductSearch.Application.Products.Commands;
using ProductSearch.Domain.Entities;
using ProductSearch.Domain.Exceptions;
using ProductSearch.Domain.Repositories;
using ProductSearch.UnitTests.TestSupport;
using Xunit;

namespace ProductSearch.UnitTests.Application;

public class UpdateProductHandlerTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 2, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task HandleAsync_WithExistingProduct_UpdatesAndPersistsIt()
    {
        var existing = Product.Create("id-1", "Mouse", "Desc", "Electronics", 19.99m, "WM-001", 100, null, Now.UtcDateTime.AddDays(-1));

        var repository = new Mock<IProductRepository>();
        repository.Setup(r => r.GetByIdAsync("id-1", It.IsAny<CancellationToken>())).ReturnsAsync(existing);

        var handler = new UpdateProductHandler(repository.Object, new FixedTimeProvider(Now));
        var command = new UpdateProductCommand("id-1", null, null, null, 24.99m, null, null);

        var result = await handler.HandleAsync(command);

        result.Price.Should().Be(24.99m);
        result.UpdatedAt.Should().Be(Now.UtcDateTime);
        repository.Verify(r => r.UpdateAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WithNonexistentId_ThrowsProductNotFoundException()
    {
        var repository = new Mock<IProductRepository>();
        repository.Setup(r => r.GetByIdAsync("missing", It.IsAny<CancellationToken>())).ReturnsAsync((Product?)null);

        var handler = new UpdateProductHandler(repository.Object, new FixedTimeProvider(Now));
        var command = new UpdateProductCommand("missing", "New name", null, null, null, null, null);

        var act = () => handler.HandleAsync(command);

        await act.Should().ThrowAsync<ProductNotFoundException>();
        repository.Verify(r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
