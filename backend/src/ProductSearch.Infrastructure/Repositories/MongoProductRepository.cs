using MongoDB.Driver;
using ProductSearch.Domain.Entities;
using ProductSearch.Domain.Repositories;
using ProductSearch.Domain.ValueObjects;
using ProductSearch.Infrastructure.Mongo;

namespace ProductSearch.Infrastructure.Repositories;

public sealed class MongoProductRepository : IProductRepository
{
    private readonly IMongoCollection<ProductDocument> _products;

    public MongoProductRepository(MongoDbContext context)
    {
        _products = context.Products;
    }

    public async Task<Product?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var document = await _products.Find(p => p.Id == id).FirstOrDefaultAsync(cancellationToken);
        return document is null ? null : ToDomain(document);
    }

    public async Task InsertAsync(Product product, CancellationToken cancellationToken = default)
    {
        await _products.InsertOneAsync(ToDocument(product), cancellationToken: cancellationToken);
    }

    public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        await _products.ReplaceOneAsync(p => p.Id == product.Id, ToDocument(product), cancellationToken: cancellationToken);
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var result = await _products.DeleteOneAsync(p => p.Id == id, cancellationToken);
        return result.DeletedCount > 0;
    }

    public async Task<bool> SkuExistsAsync(string sku, string? excludingProductId = null, CancellationToken cancellationToken = default)
    {
        var filter = Builders<ProductDocument>.Filter.Eq(p => p.Sku, sku);
        if (excludingProductId is not null)
        {
            filter &= Builders<ProductDocument>.Filter.Ne(p => p.Id, excludingProductId);
        }

        return await _products.Find(filter).AnyAsync(cancellationToken);
    }

    public async Task<SearchResult> SearchAsync(SearchQuery query, CancellationToken cancellationToken = default)
    {
        var filters = new List<FilterDefinition<ProductDocument>>();

        if (query.Keyword is not null)
        {
            filters.Add(Builders<ProductDocument>.Filter.Text(query.Keyword));
        }

        if (query.Category is not null)
        {
            filters.Add(Builders<ProductDocument>.Filter.Eq(p => p.Category, query.Category));
        }

        if (query.MinPrice is not null)
        {
            filters.Add(Builders<ProductDocument>.Filter.Gte(p => p.Price, query.MinPrice.Value));
        }

        if (query.MaxPrice is not null)
        {
            filters.Add(Builders<ProductDocument>.Filter.Lte(p => p.Price, query.MaxPrice.Value));
        }

        var filter = filters.Count == 0
            ? Builders<ProductDocument>.Filter.Empty
            : Builders<ProductDocument>.Filter.And(filters);

        var sort = BuildSort(query);

        var find = _products.Find(filter).Sort(sort);

        var totalCount = await find.CountDocumentsAsync(cancellationToken);

        var items = await find
            .Skip((query.Page - 1) * query.PageSize)
            .Limit(query.PageSize)
            .ToListAsync(cancellationToken);

        return new SearchResult(items.Select(ToDomain).ToList(), totalCount);
    }

    private static SortDefinition<ProductDocument> BuildSort(SearchQuery query)
    {
        var builder = Builders<ProductDocument>.Sort;
        var ascending = query.SortDirection == SearchSortDirection.Asc;

        return query.SortBy switch
        {
            SearchSortField.Price => ascending ? builder.Ascending(p => p.Price) : builder.Descending(p => p.Price),
            _ => ascending ? builder.Ascending(p => p.Name) : builder.Descending(p => p.Name),
        };
    }

    private static ProductDocument ToDocument(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Description = product.Description,
        Category = product.Category,
        Price = product.Price,
        Sku = product.Sku,
        StockQuantity = product.StockQuantity,
        Tags = product.Tags.ToList(),
        CreatedAt = product.CreatedAt,
        UpdatedAt = product.UpdatedAt,
    };

    private static Product ToDomain(ProductDocument document) => Product.Rehydrate(
        document.Id,
        document.Name,
        document.Description,
        document.Category,
        document.Price,
        document.Sku,
        document.StockQuantity,
        document.Tags,
        document.CreatedAt,
        document.UpdatedAt);
}
