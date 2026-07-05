using ProductSearch.Domain.Exceptions;

namespace ProductSearch.Domain.ValueObjects;

public enum SearchSortField
{
    Name,
    Price
}

public enum SearchSortDirection
{
    Asc,
    Desc
}

/// <summary>
/// A user's search/filter/sort/page intent against the catalog. Not
/// persisted — exists only for the duration of a single search request
/// (spec.md "Search Query" key entity).
/// </summary>
public sealed class SearchQuery
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;

    public string? Keyword { get; }
    public string? Category { get; }
    public decimal? MinPrice { get; }
    public decimal? MaxPrice { get; }
    public SearchSortField SortBy { get; }
    public SearchSortDirection SortDirection { get; }
    public int Page { get; }
    public int PageSize { get; }

    public SearchQuery(
        string? keyword,
        string? category,
        decimal? minPrice,
        decimal? maxPrice,
        SearchSortField sortBy = SearchSortField.Name,
        SearchSortDirection sortDirection = SearchSortDirection.Asc,
        int page = 1,
        int pageSize = DefaultPageSize)
    {
        var failures = new List<ValidationFailure>();

        // Empty/whitespace keyword means "no keyword filter" (spec.md edge case).
        Keyword = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim();
        Category = string.IsNullOrWhiteSpace(category) ? null : category.Trim();
        MinPrice = minPrice;
        MaxPrice = maxPrice;

        if (minPrice is not null && maxPrice is not null && minPrice > maxPrice)
        {
            failures.Add(new ValidationFailure(nameof(MinPrice), "minPrice must be less than or equal to maxPrice."));
        }

        if (page < 1)
        {
            failures.Add(new ValidationFailure(nameof(Page), "page must be >= 1."));
        }

        if (pageSize < 1 || pageSize > MaxPageSize)
        {
            failures.Add(new ValidationFailure(nameof(PageSize), $"pageSize must be between 1 and {MaxPageSize}."));
        }

        if (failures.Count > 0)
        {
            throw new ProductValidationException(failures);
        }

        SortBy = sortBy;
        SortDirection = sortDirection;
        Page = page;
        PageSize = pageSize;
    }
}
