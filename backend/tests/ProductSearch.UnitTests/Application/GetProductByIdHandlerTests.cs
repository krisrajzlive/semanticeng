using FluentAssertions;
using Moq;
using ProductSearch.Application.Products.Queries;
using ProductSearch.Domain.Entities;
using ProductSearch.Domain.Exceptions;
using ProductSearch.Domain.Repositories;
using Xunit;

namespace ProductSearch.UnitTests.Application;

public class GetProductByIdHandlerTests
{
    [Fact]
    public async Task HandleAsync_WithExistingId_ReturnsDto()
    {
        var product = Product.Create("id-1", "Mouse", "Desc", "Electronics", 19.99m, "WM-001", 100, null, DateTime.UtcNow);

        var repository = new Mock<IProductRepository>();
        repository.Setup(r => r.GetByIdAsync("id-1", It.IsAny<CancellationToken>())).ReturnsAsync(product);

        var handler = new GetProductByIdHandler(repository.Object);

        var result = await handler.HandleAsync(new GetProductByIdQuery("id-1"));

        result.Id.Should().Be("id-1");
        result.Sku.Should().Be("WM-001");
    }

    [Fact]
    public async Task HandleAsync_WithNonexistentId_ThrowsProductNotFoundException()
    {
        var repository = new Mock<IProductRepository>();
        repository.Setup(r => r.GetByIdAsync("missing", It.IsAny<CancellationToken>())).ReturnsAsync((Product?)null);

        var handler = new GetProductByIdHandler(repository.Object);

        var act = () => handler.HandleAsync(new GetProductByIdQuery("missing"));

        await act.Should().ThrowAsync<ProductNotFoundException>();
    }
}
