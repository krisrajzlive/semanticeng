using Microsoft.AspNetCore.Mvc;
using ProductSearch.Api.Contracts;
using ProductSearch.Application.Products;
using ProductSearch.Application.Products.Commands;
using ProductSearch.Application.Products.Queries;
using ProductSearch.Domain.ValueObjects;

namespace ProductSearch.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly CreateProductHandler _createHandler;
    private readonly UpdateProductHandler _updateHandler;
    private readonly DeleteProductHandler _deleteHandler;
    private readonly GetProductByIdHandler _getByIdHandler;
    private readonly SearchProductsHandler _searchHandler;

    public ProductsController(
        CreateProductHandler createHandler,
        UpdateProductHandler updateHandler,
        DeleteProductHandler deleteHandler,
        GetProductByIdHandler getByIdHandler,
        SearchProductsHandler searchHandler)
    {
        _createHandler = createHandler;
        _updateHandler = updateHandler;
        _deleteHandler = deleteHandler;
        _getByIdHandler = getByIdHandler;
        _searchHandler = searchHandler;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedProductResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedProductResponse>> Search(
        [FromQuery] string? q,
        [FromQuery] string? category,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] string? sortBy,
        [FromQuery] string? sortDir,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = SearchQuery.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var sortField = string.Equals(sortBy, "price", StringComparison.OrdinalIgnoreCase)
            ? SearchSortField.Price
            : SearchSortField.Name;

        var sortDirection = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase)
            ? SearchSortDirection.Desc
            : SearchSortDirection.Asc;

        var query = new SearchProductsQuery(q, category, minPrice, maxPrice, sortField, sortDirection, page, pageSize);
        var result = await _searchHandler.HandleAsync(query, cancellationToken);

        return Ok(new PagedProductResponse(result.Items, result.TotalCount, result.Page, result.PageSize));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDto>> GetById(string id, CancellationToken cancellationToken)
    {
        var product = await _getByIdHandler.HandleAsync(new GetProductByIdQuery(id), cancellationToken);
        return Ok(product);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductDto>> Create(CreateProductRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateProductCommand(
            request.Name!,
            request.Description!,
            request.Category!,
            request.Price,
            request.Sku!,
            request.StockQuantity,
            request.Tags);

        var product = await _createHandler.HandleAsync(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDto>> Update(string id, UpdateProductRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateProductCommand(
            id,
            request.Name,
            request.Description,
            request.Category,
            request.Price,
            request.StockQuantity,
            request.Tags);

        var product = await _updateHandler.HandleAsync(command, cancellationToken);
        return Ok(product);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        await _deleteHandler.HandleAsync(new DeleteProductCommand(id), cancellationToken);
        return NoContent();
    }
}

public sealed record PagedProductResponse(IReadOnlyList<ProductDto> Items, long TotalCount, int Page, int PageSize);
