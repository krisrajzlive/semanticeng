using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using ProductSearch.Api.Contracts;
using ProductSearch.Application.Products;
using ProductSearch.IntegrationTests.TestSupport;
using Xunit;

namespace ProductSearch.IntegrationTests;

[Collection("api")]
public class ProductsUpdateTests
{
    private readonly HttpClient _client;

    public ProductsUpdateTests(ProductSearchApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<ProductDto> CreateProductAsync()
    {
        var sku = $"WM-{Guid.NewGuid():N}";
        var response = await _client.PostAsJsonAsync("/api/products",
            new CreateProductRequest("Mouse", "Desc", "Electronics", 19.99m, sku, 100, null));
        return (await response.Content.ReadFromJsonAsync<ProductDto>())!;
    }

    [Fact]
    public async Task Put_WithValidData_Returns200AndUpdatesPrice()
    {
        var product = await CreateProductAsync();

        var response = await _client.PutAsJsonAsync($"/api/products/{product.Id}",
            new UpdateProductRequest(null, null, null, 24.99m, null, null));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await response.Content.ReadFromJsonAsync<ProductDto>();
        updated!.Price.Should().Be(24.99m);
        updated.UpdatedAt.Should().BeAfter(product.UpdatedAt);
    }

    [Fact]
    public async Task Put_WithNegativePrice_Returns400AndLeavesProductUnchanged()
    {
        var product = await CreateProductAsync();

        var response = await _client.PutAsJsonAsync($"/api/products/{product.Id}",
            new UpdateProductRequest(null, null, null, -1m, null, null));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var getResponse = await _client.GetAsync($"/api/products/{product.Id}");
        var unchanged = await getResponse.Content.ReadFromJsonAsync<ProductDto>();
        unchanged!.Price.Should().Be(product.Price);
    }

    [Fact]
    public async Task Put_WithNonexistentId_Returns404()
    {
        var response = await _client.PutAsJsonAsync($"/api/products/{Guid.NewGuid():N}",
            new UpdateProductRequest("New name", null, null, null, null, null));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
