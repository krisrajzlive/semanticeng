using ProductSearch.Domain.Exceptions;

namespace ProductSearch.Domain.Entities;

public sealed class Product
{
    public const int NameMaxLength = 200;
    public const int DescriptionMaxLength = 2000;

    public string Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public string Category { get; private set; }
    public decimal Price { get; private set; }
    public string Sku { get; private set; }
    public int StockQuantity { get; private set; }
    public IReadOnlyList<string> Tags { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Product(
        string id,
        string name,
        string description,
        string category,
        decimal price,
        string sku,
        int stockQuantity,
        IReadOnlyList<string> tags,
        DateTime createdAt,
        DateTime updatedAt)
    {
        Id = id;
        Name = name;
        Description = description;
        Category = category;
        Price = price;
        Sku = sku;
        StockQuantity = stockQuantity;
        Tags = tags;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    /// <summary>
    /// Creates a new product. Collects every invalid/missing field and throws
    /// once with all of them (spec.md FR-012), rather than failing on the
    /// first invalid field found.
    /// </summary>
    public static Product Create(
        string? id,
        string? name,
        string? description,
        string? category,
        decimal price,
        string? sku,
        int stockQuantity,
        IEnumerable<string>? tags,
        DateTime nowUtc)
    {
        var failures = new List<ValidationFailure>();
        ValidateName(name, failures);
        ValidateDescription(description, failures);
        ValidateCategory(category, failures);
        ValidatePrice(price, failures);
        ValidateSku(sku, failures);
        ValidateStockQuantity(stockQuantity, failures);

        if (failures.Count > 0)
        {
            throw new ProductValidationException(failures);
        }

        return new Product(
            id ?? string.Empty,
            name!.Trim(),
            description!.Trim(),
            category!.Trim(),
            price,
            sku!.Trim(),
            stockQuantity,
            (tags ?? Enumerable.Empty<string>()).ToList(),
            nowUtc,
            nowUtc);
    }

    /// <summary>
    /// Applies a partial update. Only fields explicitly supplied (non-null)
    /// are changed; every supplied field is still validated together (FR-012).
    /// Refreshes UpdatedAt on success.
    /// </summary>
    public void Update(
        string? name,
        string? description,
        string? category,
        decimal? price,
        int? stockQuantity,
        IEnumerable<string>? tags,
        DateTime nowUtc)
    {
        var failures = new List<ValidationFailure>();

        if (name is not null) ValidateName(name, failures);
        if (description is not null) ValidateDescription(description, failures);
        if (category is not null) ValidateCategory(category, failures);
        if (price is not null) ValidatePrice(price.Value, failures);
        if (stockQuantity is not null) ValidateStockQuantity(stockQuantity.Value, failures);

        if (failures.Count > 0)
        {
            throw new ProductValidationException(failures);
        }

        if (name is not null) Name = name.Trim();
        if (description is not null) Description = description.Trim();
        if (category is not null) Category = category.Trim();
        if (price is not null) Price = price.Value;
        if (stockQuantity is not null) StockQuantity = stockQuantity.Value;
        if (tags is not null) Tags = tags.ToList();

        UpdatedAt = nowUtc;
    }

    /// <summary>
    /// Reconstitutes a Product from persisted data. Bypasses validation
    /// intentionally — data already passed validation when it was written.
    /// </summary>
    public static Product Rehydrate(
        string id,
        string name,
        string description,
        string category,
        decimal price,
        string sku,
        int stockQuantity,
        IReadOnlyList<string> tags,
        DateTime createdAt,
        DateTime updatedAt)
    {
        return new Product(id, name, description, category, price, sku, stockQuantity, tags, createdAt, updatedAt);
    }

    private static void ValidateName(string? name, List<ValidationFailure> failures)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            failures.Add(new ValidationFailure(nameof(Name), "Name is required."));
        }
        else if (name.Length > NameMaxLength)
        {
            failures.Add(new ValidationFailure(nameof(Name), $"Name must be at most {NameMaxLength} characters."));
        }
    }

    private static void ValidateDescription(string? description, List<ValidationFailure> failures)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            failures.Add(new ValidationFailure(nameof(Description), "Description is required."));
        }
        else if (description.Length > DescriptionMaxLength)
        {
            failures.Add(new ValidationFailure(nameof(Description), $"Description must be at most {DescriptionMaxLength} characters."));
        }
    }

    private static void ValidateCategory(string? category, List<ValidationFailure> failures)
    {
        if (string.IsNullOrWhiteSpace(category))
        {
            failures.Add(new ValidationFailure(nameof(Category), "Category is required."));
        }
    }

    private static void ValidatePrice(decimal price, List<ValidationFailure> failures)
    {
        if (price < 0)
        {
            failures.Add(new ValidationFailure(nameof(Price), "Price must be greater than or equal to 0."));
        }
    }

    private static void ValidateSku(string? sku, List<ValidationFailure> failures)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            failures.Add(new ValidationFailure(nameof(Sku), "SKU is required."));
        }
    }

    private static void ValidateStockQuantity(int stockQuantity, List<ValidationFailure> failures)
    {
        if (stockQuantity < 0)
        {
            failures.Add(new ValidationFailure(nameof(StockQuantity), "StockQuantity must be greater than or equal to 0."));
        }
    }
}
