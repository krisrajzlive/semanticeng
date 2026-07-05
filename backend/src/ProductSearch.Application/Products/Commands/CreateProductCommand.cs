namespace ProductSearch.Application.Products.Commands;

public sealed record CreateProductCommand(
    string Name,
    string Description,
    string Category,
    decimal Price,
    string Sku,
    int StockQuantity,
    IReadOnlyList<string>? Tags);
