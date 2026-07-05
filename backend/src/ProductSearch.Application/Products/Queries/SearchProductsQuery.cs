using ProductSearch.Domain.ValueObjects;

namespace ProductSearch.Application.Products.Queries;

public sealed record SearchProductsQuery(
    string? Keyword,
    string? Category,
    decimal? MinPrice,
    decimal? MaxPrice,
    SearchSortField SortBy,
    SearchSortDirection SortDirection,
    int Page,
    int PageSize);
