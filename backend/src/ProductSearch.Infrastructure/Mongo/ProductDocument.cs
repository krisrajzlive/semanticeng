using MongoDB.Bson.Serialization.Attributes;

namespace ProductSearch.Infrastructure.Mongo;

/// <summary>
/// BSON-mapped persistence model for a product. Deliberately separate from
/// ProductSearch.Domain.Entities.Product so the Domain layer stays free of
/// MongoDB attributes (constitution Principle I).
/// </summary>
public sealed class ProductDocument
{
    [BsonId]
    public string Id { get; set; } = string.Empty;

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("description")]
    public string Description { get; set; } = string.Empty;

    [BsonElement("category")]
    public string Category { get; set; } = string.Empty;

    [BsonElement("price")]
    public decimal Price { get; set; }

    [BsonElement("sku")]
    public string Sku { get; set; } = string.Empty;

    [BsonElement("stockQuantity")]
    public int StockQuantity { get; set; }

    [BsonElement("tags")]
    public List<string> Tags { get; set; } = new();

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; }

    [BsonElement("updatedAt")]
    public DateTime UpdatedAt { get; set; }
}
