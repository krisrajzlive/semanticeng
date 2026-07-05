using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using ProductSearch.Api.Contracts;
using ProductSearch.Application.Products;
using ProductSearch.IntegrationTests.TestSupport;
using Xunit;

namespace ProductSearch.IntegrationTests;

[Collection("api")]
public class ProductsGetByIdTests
{
    private readonly HttpClient _client;

    public ProductsGetByIdTests(ProductSearchApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_WithExistingId_Returns200()
    {
        var sku = $"WM-{Guid.NewGuid():N}";
        var createResponse = await _client.PostAsJsonAsync("/api/products",
            new CreateProductRequest("Mouse", "Desc", "Electronics", 9.99m, sku, 10, null));
        var created = await createResponse.Content.ReadFromJsonAsync<ProductDto>();

        var response = await _client.GetAsync($"/api/products/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var product = await response.Content.ReadFromJsonAsync<ProductDto>();
        product!.Id.Should().Be(created.Id);
    }

    [Fact]
    public async Task Get_WithNonexistentId_Returns404()
    {
        var response = await _client.GetAsync($"/api/products/{Guid.NewGuid():N}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
