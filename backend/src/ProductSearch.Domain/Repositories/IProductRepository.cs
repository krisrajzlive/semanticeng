using ProductSearch.Domain.Entities;
using ProductSearch.Domain.ValueObjects;

namespace ProductSearch.Domain.Repositories;

public sealed record SearchResult(IReadOnlyList<Product> Items, long TotalCount);

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    Task InsertAsync(Product product, CancellationToken cancellationToken = default);

    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <returns>true if a product with the given id existed and was deleted.</returns>
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);

    Task<bool> SkuExistsAsync(string sku, string? excludingProductId = null, CancellationToken cancellationToken = default);

    Task<SearchResult> SearchAsync(SearchQuery query, CancellationToken cancellationToken = default);
}
