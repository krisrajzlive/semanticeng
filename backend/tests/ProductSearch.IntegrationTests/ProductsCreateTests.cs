using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using ProductSearch.Api.Contracts;
using ProductSearch.Application.Products;
using ProductSearch.IntegrationTests.TestSupport;
using Xunit;

namespace ProductSearch.IntegrationTests;

[Collection("api")]
public class ProductsCreateTests
{
    private readonly HttpClient _client;

    public ProductsCreateTests(ProductSearchApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private static CreateProductRequest ValidRequest(string sku) => new(
        "Wireless Mouse", "Ergonomic wireless mouse", "Electronics", 19.99m, sku, 100, new[] { "wireless", "mouse" });

    [Fact]
    public async Task Post_WithValidData_Returns201AndPersistedProduct()
    {
        var sku = $"WM-{Guid.NewGuid():N}";

        var response = await _client.PostAsJsonAsync("/api/products", ValidRequest(sku));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<ProductDto>();
        created.Should().NotBeNull();
        created!.Sku.Should().Be(sku);
        created.Id.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Post_WithDuplicateSku_Returns409()
    {
        var sku = $"WM-{Guid.NewGuid():N}";
        await _client.PostAsJsonAsync("/api/products", ValidRequest(sku));

        var response = await _client.PostAsJsonAsync("/api/products", ValidRequest(sku));

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Post_WithNegativePrice_Returns400WithFieldError()
    {
        var request = ValidRequest($"WM-{Guid.NewGuid():N}") with { Price = -5m };

        var response = await _client.PostAsJsonAsync("/api/products", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadFromJsonAsync<ValidationErrorResponse>();
        body!.Errors.Should().ContainSingle(e => e.Field == "Price");
    }
}
