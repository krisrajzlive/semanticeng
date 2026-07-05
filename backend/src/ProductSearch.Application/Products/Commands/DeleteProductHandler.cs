using ProductSearch.Domain.Exceptions;
using ProductSearch.Domain.Repositories;

namespace ProductSearch.Application.Products.Commands;

public sealed class DeleteProductHandler
{
    private readonly IProductRepository _repository;

    public DeleteProductHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task HandleAsync(DeleteProductCommand command, CancellationToken cancellationToken = default)
    {
        var deleted = await _repository.DeleteAsync(command.Id, cancellationToken);
        if (!deleted)
        {
            throw new ProductNotFoundException(command.Id);
        }
    }
}
