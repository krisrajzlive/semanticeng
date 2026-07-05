using ProductSearch.Domain.Entities;

namespace ProductSearch.Application.Products;

public sealed record ProductDto(
    string Id,
    string Name,
    string Description,
    string Category,
    decimal Price,
    string Sku,
    int StockQuantity,
    IReadOnlyList<string> Tags,
    DateTime CreatedAt,
    DateTime UpdatedAt)
{
    public static ProductDto FromDomain(Product product) => new(
        product.Id,
        product.Name,
        product.Description,
        product.Category,
        product.Price,
        product.Sku,
        product.StockQuantity,
        product.Tags,
        product.CreatedAt,
        product.UpdatedAt);
}
