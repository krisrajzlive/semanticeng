using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ProductSearch.Infrastructure.Mongo;

public sealed class MongoDbContext
{
    public IMongoDatabase Database { get; }
    public IMongoCollection<ProductDocument> Products { get; }

    public MongoDbContext(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        Database = client.GetDatabase(settings.Value.DatabaseName);
        Products = Database.GetCollection<ProductDocument>("products");
    }
}
