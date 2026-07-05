namespace ProductSearch.Domain.Exceptions;

public sealed class ProductNotFoundException : DomainException
{
    public string ProductId { get; }

    public ProductNotFoundException(string productId)
        : base($"Product with id '{productId}' was not found.")
    {
        ProductId = productId;
    }
}
