using Microsoft.AspNetCore.Mvc;
using ProductSearch.Api.Contracts;
using ProductSearch.Domain.Exceptions;

namespace ProductSearch.Api.Middleware;

/// <summary>
/// Maps domain exceptions to the response shapes defined in
/// contracts/products-api.yaml, and ensures no failure is ever silent
/// (constitution Principle VII).
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ProductValidationException ex)
        {
            _logger.LogWarning(ex, "Validation failed for {Path}", context.Request.Path);
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            var body = new ValidationErrorResponse(
                ex.Failures.Select(f => new ValidationErrorItem(f.Field, f.Message)).ToList());
            await context.Response.WriteAsJsonAsync(body);
        }
        catch (DuplicateSkuException ex)
        {
            _logger.LogWarning(ex, "Duplicate SKU on {Path}: {Sku}", context.Request.Path, ex.Sku);
            context.Response.StatusCode = StatusCodes.Status409Conflict;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Title = "Duplicate SKU",
                Detail = ex.Message,
                Status = StatusCodes.Status409Conflict
            });
        }
        catch (ProductNotFoundException ex)
        {
            _logger.LogInformation(ex, "Product not found for {Path}", context.Request.Path);
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Title = "Product not found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception for {Path}", context.Request.Path);
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Title = "An unexpected error occurred",
                Status = StatusCodes.Status500InternalServerError
            });
        }
    }
}
