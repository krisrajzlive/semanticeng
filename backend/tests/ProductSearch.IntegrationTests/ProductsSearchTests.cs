using System.Net.Http.Json;
using FluentAssertions;
using ProductSearch.Api.Contracts;
using ProductSearch.Api.Controllers;
using ProductSearch.IntegrationTests.TestSupport;
using Xunit;

namespace ProductSearch.IntegrationTests;

[Collection("api")]
public class ProductsSearchTests
{
    private readonly HttpClient _client;

    public ProductsSearchTests(ProductSearchApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task SeedAsync(string category, string name, string description, decimal price, IReadOnlyList<string>? tags = null)
    {
        var response = await _client.PostAsJsonAsync("/api/products", new CreateProductRequest(
            name, description, category, price, $"SKU-{Guid.NewGuid():N}", 10, tags));
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Get_WithKeywordMatchingName_ReturnsThatProduct()
    {
        var category = $"Cat-{Guid.NewGuid():N}";
        var keyword = $"Zorbex{Guid.NewGuid():N}";
        await SeedAsync(category, $"{keyword} Widget", "A widget", 10m);

        var response = await _client.GetAsync($"/api/products?q={keyword}");

        var results = await response.Content.ReadFromJsonAsync<PagedProductResponse>();
        results!.Items.Should().ContainSingle(p => p.Name.Contains(keyword));
    }

    [Fact]
    public async Task Get_WithCategoryAndPriceRange_ReturnsOnlyMatchingProducts()
    {
        var category = $"Cat-{Guid.NewGuid():N}";
        await SeedAsync(category, "Cheap Item", "desc", 5m);
        await SeedAsync(category, "Mid Item", "desc", 15m);
        await SeedAsync(category, "Expensive Item", "desc", 50m);

        var response = await _client.GetAsync($"/api/products?category={category}&minPrice=10&maxPrice=20");

        var results = await response.Content.ReadFromJsonAsync<PagedProductResponse>();
        results!.Items.Should().ContainSingle(p => p.Name == "Mid Item");
    }

    [Fact]
    public async Task Get_WithNoMatches_ReturnsEmptyItemsWith200NotAnError()
    {
        var response = await _client.GetAsync($"/api/products?q=definitely-nonexistent-{Guid.NewGuid():N}");

        response.IsSuccessStatusCode.Should().BeTrue();
        var results = await response.Content.ReadFromJsonAsync<PagedProductResponse>();
        results!.Items.Should().BeEmpty();
        results.TotalCount.Should().Be(0);
    }

    [Fact]
    public async Task Get_WithPageBeyondLastPage_ReturnsEmptyItemsNotAnError()
    {
        var category = $"Cat-{Guid.NewGuid():N}";
        await SeedAsync(category, "Only Item", "desc", 10m);

        var response = await _client.GetAsync($"/api/products?category={category}&page=999&pageSize=20");

        response.IsSuccessStatusCode.Should().BeTrue();
        var results = await response.Content.ReadFromJsonAsync<PagedProductResponse>();
        results!.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task Get_SortedByPriceDescending_ReturnsHighestPriceFirst()
    {
        var category = $"Cat-{Guid.NewGuid():N}";
        await SeedAsync(category, "A", "desc", 5m);
        await SeedAsync(category, "B", "desc", 50m);
        await SeedAsync(category, "C", "desc", 25m);

        var response = await _client.GetAsync($"/api/products?category={category}&sortBy=price&sortDir=desc");

        var results = await response.Content.ReadFromJsonAsync<PagedProductResponse>();
        results!.Items.Select(p => p.Price).Should().BeInDescendingOrder();
    }

    [Fact]
    public async Task Get_WithPagination_SplitsResultsAcrossPagesCorrectly()
    {
        var category = $"Cat-{Guid.NewGuid():N}";
        for (var i = 0; i < 5; i++)
        {
            await SeedAsync(category, $"Item{i}", "desc", 10m + i);
        }

        var page1 = await (await _client.GetAsync($"/api/products?category={category}&pageSize=2&page=1")).Content.ReadFromJsonAsync<PagedProductResponse>();
        var page2 = await (await _client.GetAsync($"/api/products?category={category}&pageSize=2&page=2")).Content.ReadFromJsonAsync<PagedProductResponse>();

        page1!.Items.Should().HaveCount(2);
        page2!.Items.Should().HaveCount(2);
        page1.TotalCount.Should().Be(5);
        page1.Items.Select(p => p.Id).Should().NotIntersectWith(page2.Items.Select(p => p.Id));
    }
}
