using ProductSearch.Application.Common;
using ProductSearch.Domain.Repositories;
using ProductSearch.Domain.ValueObjects;

namespace ProductSearch.Application.Products.Queries;

public sealed class SearchProductsHandler
{
    private readonly IProductRepository _repository;

    public SearchProductsHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<ProductDto>> HandleAsync(SearchProductsQuery query, CancellationToken cancellationToken = default)
    {
        var searchQuery = new SearchQuery(
            query.Keyword,
            query.Category,
            query.MinPrice,
            query.MaxPrice,
            query.SortBy,
            query.SortDirection,
            query.Page,
            query.PageSize);

        var result = await _repository.SearchAsync(searchQuery, cancellationToken);

        var items = result.Items.Select(ProductDto.FromDomain).ToList();
        return new PagedResult<ProductDto>(items, result.TotalCount, searchQuery.Page, searchQuery.PageSize);
    }
}
