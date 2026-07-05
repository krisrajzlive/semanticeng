using ProductSearch.Domain.Entities;
using ProductSearch.Domain.Exceptions;
using ProductSearch.Domain.Repositories;

namespace ProductSearch.Application.Products.Commands;

public sealed class CreateProductHandler
{
    private readonly IProductRepository _repository;
    private readonly TimeProvider _timeProvider;

    public CreateProductHandler(IProductRepository repository, TimeProvider timeProvider)
    {
        _repository = repository;
        _timeProvider = timeProvider;
    }

    public async Task<ProductDto> HandleAsync(CreateProductCommand command, CancellationToken cancellationToken = default)
    {
        if (await _repository.SkuExistsAsync(command.Sku, excludingProductId: null, cancellationToken))
        {
            throw new DuplicateSkuException(command.Sku);
        }

        var id = Guid.NewGuid().ToString("N");
        var product = Product.Create(
            id,
            command.Name,
            command.Description,
            command.Category,
            command.Price,
            command.Sku,
            command.StockQuantity,
            command.Tags,
            _timeProvider.GetUtcNow().UtcDateTime);

        await _repository.InsertAsync(product, cancellationToken);

        return ProductDto.FromDomain(product);
    }
}
