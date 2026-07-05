namespace ProductSearch.Api.Contracts;

public sealed record CreateProductRequest(
    string? Name,
    string? Description,
    string? Category,
    decimal Price,
    string? Sku,
    int StockQuantity,
    IReadOnlyList<string>? Tags);

public sealed record UpdateProductRequest(
    string? Name,
    string? Description,
    string? Category,
    decimal? Price,
    int? StockQuantity,
    IReadOnlyList<string>? Tags);

public sealed record ValidationErrorItem(string Field, string Message);

public sealed record ValidationErrorResponse(IReadOnlyList<ValidationErrorItem> Errors);
