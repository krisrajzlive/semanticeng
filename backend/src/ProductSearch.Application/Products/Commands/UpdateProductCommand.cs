namespace ProductSearch.Application.Products.Commands;

public sealed record UpdateProductCommand(
    string Id,
    string? Name,
    string? Description,
    string? Category,
    decimal? Price,
    int? StockQuantity,
    IReadOnlyList<string>? Tags);
