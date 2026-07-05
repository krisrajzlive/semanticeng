using FluentAssertions;
using ProductSearch.Domain.Exceptions;
using ProductSearch.Domain.ValueObjects;
using Xunit;

namespace ProductSearch.UnitTests.Domain;

public class SearchQueryTests
{
    [Fact]
    public void Constructor_WithMinPriceGreaterThanMaxPrice_ThrowsValidationException()
    {
        var act = () => new SearchQuery(keyword: null, category: null, minPrice: 50m, maxPrice: 10m);

        act.Should().Throw<ProductValidationException>()
            .Which.Failures.Should().ContainSingle(f => f.Field == "MinPrice");
    }

    [Fact]
    public void Constructor_WithEmptyKeyword_TreatsItAsNoKeywordFilter()
    {
        var query = new SearchQuery(keyword: "   ", category: null, minPrice: null, maxPrice: null);

        query.Keyword.Should().BeNull();
    }

    [Fact]
    public void Constructor_WithPageLessThanOne_ThrowsValidationException()
    {
        var act = () => new SearchQuery(keyword: null, category: null, minPrice: null, maxPrice: null, page: 0);

        act.Should().Throw<ProductValidationException>()
            .Which.Failures.Should().ContainSingle(f => f.Field == "Page");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Constructor_WithOutOfRangePageSize_ThrowsValidationException(int pageSize)
    {
        var act = () => new SearchQuery(keyword: null, category: null, minPrice: null, maxPrice: null, pageSize: pageSize);

        act.Should().Throw<ProductValidationException>()
            .Which.Failures.Should().ContainSingle(f => f.Field == "PageSize");
    }

    [Fact]
    public void Constructor_WithValidRange_DoesNotThrow()
    {
        var query = new SearchQuery(keyword: "mouse", category: "Electronics", minPrice: 10m, maxPrice: 50m);

        query.MinPrice.Should().Be(10m);
        query.MaxPrice.Should().Be(50m);
    }

    [Fact]
    public void Constructor_UsesDefaults_WhenNotSpecified()
    {
        var query = new SearchQuery(keyword: null, category: null, minPrice: null, maxPrice: null);

        query.SortBy.Should().Be(SearchSortField.Name);
        query.SortDirection.Should().Be(SearchSortDirection.Asc);
        query.Page.Should().Be(1);
        query.PageSize.Should().Be(SearchQuery.DefaultPageSize);
    }
}
