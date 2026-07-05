using ProductSearch.Domain.Exceptions;
using ProductSearch.Domain.Repositories;

namespace ProductSearch.Application.Products.Commands;

public sealed class UpdateProductHandler
{
    private readonly IProductRepository _repository;
    private readonly TimeProvider _timeProvider;

    public UpdateProductHandler(IProductRepository repository, TimeProvider timeProvider)
    {
        _repository = repository;
        _timeProvider = timeProvider;
    }

    public async Task<ProductDto> HandleAsync(UpdateProductCommand command, CancellationToken cancellationToken = default)
    {
        var product = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new ProductNotFoundException(command.Id);

        product.Update(
            command.Name,
            command.Description,
            command.Category,
            command.Price,
            command.StockQuantity,
            command.Tags,
            _timeProvider.GetUtcNow().UtcDateTime);

        await _repository.UpdateAsync(product, cancellationToken);

        return ProductDto.FromDomain(product);
    }
}
