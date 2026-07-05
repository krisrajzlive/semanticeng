using MongoDB.Driver;

namespace ProductSearch.Infrastructure.Mongo;

/// <summary>
/// Idempotently ensures the indexes required by data-model.md exist. Runs on
/// app startup regardless of whether the underlying MongoDB instance was
/// provisioned via database/init/init-db.js (docker-compose) or is a bare
/// container (e.g., Testcontainers in integration tests).
/// </summary>
public sealed class MongoIndexInitializer
{
    private readonly MongoDbContext _context;

    public MongoIndexInitializer(MongoDbContext context)
    {
        _context = context;
    }

    public async Task EnsureIndexesAsync(CancellationToken cancellationToken = default)
    {
        var uniqueSku = new CreateIndexModel<ProductDocument>(
            Builders<ProductDocument>.IndexKeys.Ascending(p => p.Sku),
            new CreateIndexOptions { Unique = true, Name = "uniq_sku" });

        var textSearch = new CreateIndexModel<ProductDocument>(
            Builders<ProductDocument>.IndexKeys
                .Text(p => p.Name)
                .Text(p => p.Description)
                .Text(p => p.Tags),
            new CreateIndexOptions { Name = "text_search_name_description_tags" });

        var categoryPrice = new CreateIndexModel<ProductDocument>(
            Builders<ProductDocument>.IndexKeys
                .Ascending(p => p.Category)
                .Ascending(p => p.Price),
            new CreateIndexOptions { Name = "category_price" });

        await _context.Products.Indexes.CreateManyAsync(
            new[] { uniqueSku, textSearch, categoryPrice },
            cancellationToken);
    }
}
