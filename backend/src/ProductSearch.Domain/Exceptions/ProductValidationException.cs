namespace ProductSearch.Domain.Exceptions;

public sealed record ValidationFailure(string Field, string Message);

/// <summary>
/// Carries every invalid/missing field found during validation, not just the
/// first one (spec.md FR-012 and its accompanying edge case).
/// </summary>
public sealed class ProductValidationException : DomainException
{
    public IReadOnlyList<ValidationFailure> Failures { get; }

    public ProductValidationException(IReadOnlyList<ValidationFailure> failures)
        : base("Product validation failed: " + string.Join("; ", failures.Select(f => $"{f.Field}: {f.Message}")))
    {
        if (failures.Count == 0)
        {
            throw new ArgumentException("At least one validation failure is required.", nameof(failures));
        }

        Failures = failures;
    }
}
