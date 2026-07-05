using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using ProductSearch.Api.Contracts;
using ProductSearch.Api.Controllers;
using ProductSearch.Application.Products;
using ProductSearch.IntegrationTests.TestSupport;
using Xunit;

namespace ProductSearch.IntegrationTests;

[Collection("api")]
public class ProductsDeleteTests
{
    private readonly HttpClient _client;

    public ProductsDeleteTests(ProductSearchApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Delete_WithExistingId_Returns204AndRemovesFromRetrievalAndSearch()
    {
        var uniqueTag = $"tag-{Guid.NewGuid():N}";
        var sku = $"WM-{Guid.NewGuid():N}";
        var createResponse = await _client.PostAsJsonAsync("/api/products",
            new CreateProductRequest("Mouse", "Desc", "Electronics", 19.99m, sku, 100, new[] { uniqueTag }));
        var created = (await createResponse.Content.ReadFromJsonAsync<ProductDto>())!;

        var deleteResponse = await _client.DeleteAsync($"/api/products/{created.Id}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var getResponse = await _client.GetAsync($"/api/products/{created.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var searchResponse = await _client.GetAsync($"/api/products?q={uniqueTag}");
        var results = await searchResponse.Content.ReadFromJsonAsync<PagedProductResponse>();
        results!.Items.Should().NotContain(p => p.Id == created.Id);
    }

    [Fact]
    public async Task Delete_WithNonexistentId_Returns404RatherThanSilentSuccess()
    {
        var response = await _client.DeleteAsync($"/api/products/{Guid.NewGuid():N}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
