using ProductSearch.Domain.Exceptions;
using ProductSearch.Domain.Repositories;

namespace ProductSearch.Application.Products.Queries;

public sealed class GetProductByIdHandler
{
    private readonly IProductRepository _repository;

    public GetProductByIdHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProductDto> HandleAsync(GetProductByIdQuery query, CancellationToken cancellationToken = default)
    {
        var product = await _repository.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new ProductNotFoundException(query.Id);

        return ProductDto.FromDomain(product);
    }
}
