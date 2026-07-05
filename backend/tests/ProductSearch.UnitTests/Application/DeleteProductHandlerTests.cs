using FluentAssertions;
using Moq;
using ProductSearch.Application.Products.Commands;
using ProductSearch.Domain.Exceptions;
using ProductSearch.Domain.Repositories;
using Xunit;

namespace ProductSearch.UnitTests.Application;

public class DeleteProductHandlerTests
{
    [Fact]
    public async Task HandleAsync_WithExistingId_DeletesSuccessfully()
    {
        var repository = new Mock<IProductRepository>();
        repository.Setup(r => r.DeleteAsync("id-1", It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var handler = new DeleteProductHandler(repository.Object);

        var act = () => handler.HandleAsync(new DeleteProductCommand("id-1"));

        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task HandleAsync_WithNonexistentId_ThrowsProductNotFoundException()
    {
        var repository = new Mock<IProductRepository>();
        repository.Setup(r => r.DeleteAsync("missing", It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var handler = new DeleteProductHandler(repository.Object);

        var act = () => handler.HandleAsync(new DeleteProductCommand("missing"));

        await act.Should().ThrowAsync<ProductNotFoundException>();
    }
}
