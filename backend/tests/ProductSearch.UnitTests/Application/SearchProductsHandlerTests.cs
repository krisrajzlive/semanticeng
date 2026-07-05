using FluentAssertions;
using Moq;
using ProductSearch.Application.Products.Queries;
using ProductSearch.Domain.Entities;
using ProductSearch.Domain.Exceptions;
using ProductSearch.Domain.Repositories;
using ProductSearch.Domain.ValueObjects;
using Xunit;

namespace ProductSearch.UnitTests.Application;

public class SearchProductsHandlerTests
{
    [Fact]
    public async Task HandleAsync_WithMatches_ReturnsMappedPagedResult()
    {
        var product = Product.Create("id-1", "Mouse", "Desc", "Electronics", 19.99m, "WM-001", 100, null, DateTime.UtcNow);

        var repository = new Mock<IProductRepository>();
        repository.Setup(r => r.SearchAsync(It.IsAny<SearchQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new SearchResult(new[] { product }, 1));

        var handler = new SearchProductsHandler(repository.Object);
        var query = new SearchProductsQuery("mouse", null, null, null, SearchSortField.Name, SearchSortDirection.Asc, 1, 20);

        var result = await handler.HandleAsync(query);

        result.Items.Should().ContainSingle(p => p.Sku == "WM-001");
        result.TotalCount.Should().Be(1);
        result.Page.Should().Be(1);
    }

    [Fact]
    public async Task HandleAsync_WithNoMatches_ReturnsEmptyItemsNotAnError()
    {
        var repository = new Mock<IProductRepository>();
        repository.Setup(r => r.SearchAsync(It.IsAny<SearchQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new SearchResult(Array.Empty<Product>(), 0));

        var handler = new SearchProductsHandler(repository.Object);
        var query = new SearchProductsQuery("nonexistent-keyword", null, null, null, SearchSortField.Name, SearchSortDirection.Asc, 1, 20);

        var result = await handler.HandleAsync(query);

        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
    }

    [Fact]
    public async Task HandleAsync_WithMinPriceGreaterThanMaxPrice_ThrowsValidationException()
    {
        var repository = new Mock<IProductRepository>();
        var handler = new SearchProductsHandler(repository.Object);
        var query = new SearchProductsQuery(null, null, MinPrice: 100m, MaxPrice: 10m, SearchSortField.Name, SearchSortDirection.Asc, 1, 20);

        var act = () => handler.HandleAsync(query);

        await act.Should().ThrowAsync<ProductValidationException>();
    }
}
