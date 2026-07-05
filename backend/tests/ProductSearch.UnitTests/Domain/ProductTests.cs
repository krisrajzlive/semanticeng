using FluentAssertions;
using ProductSearch.Domain.Entities;
using ProductSearch.Domain.Exceptions;
using Xunit;

namespace ProductSearch.UnitTests.Domain;

public class ProductTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private static Product CreateValidProduct() => Product.Create(
        "id-1", "Wireless Mouse", "Ergonomic wireless mouse", "Electronics",
        19.99m, "WM-001", 100, new[] { "wireless", "mouse" }, Now);

    [Fact]
    public void Create_WithValidData_SetsAllFieldsAndTimestamps()
    {
        var product = CreateValidProduct();

        product.Name.Should().Be("Wireless Mouse");
        product.Sku.Should().Be("WM-001");
        product.CreatedAt.Should().Be(Now);
        product.UpdatedAt.Should().Be(Now);
    }

    [Fact]
    public void Create_WithMultipleInvalidFields_ReportsAllOfThemTogether()
    {
        // Missing name AND description AND negative price AND negative stock,
        // all at once — must not short-circuit on the first failure (FR-012).
        var act = () => Product.Create(
            "id-1", name: "", description: "", category: "Electronics",
            price: -5m, sku: "WM-001", stockQuantity: -1, tags: null, nowUtc: Now);

        act.Should().Throw<ProductValidationException>()
            .Which.Failures.Select(f => f.Field).Should()
            .BeEquivalentTo(new[] { "Name", "Description", "Price", "StockQuantity" });
    }

    [Fact]
    public void Create_WithNegativePrice_ThrowsValidationException()
    {
        var act = () => Product.Create(
            "id-1", "Name", "Description", "Category", -0.01m, "SKU-1", 10, null, Now);

        act.Should().Throw<ProductValidationException>()
            .Which.Failures.Should().ContainSingle(f => f.Field == "Price");
    }

    [Fact]
    public void Create_WithNegativeStockQuantity_ThrowsValidationException()
    {
        var act = () => Product.Create(
            "id-1", "Name", "Description", "Category", 10m, "SKU-1", -1, null, Now);

        act.Should().Throw<ProductValidationException>()
            .Which.Failures.Should().ContainSingle(f => f.Field == "StockQuantity");
    }

    [Fact]
    public void Create_WithMissingSku_ThrowsValidationException()
    {
        var act = () => Product.Create(
            "id-1", "Name", "Description", "Category", 10m, sku: "  ", stockQuantity: 1, tags: null, nowUtc: Now);

        act.Should().Throw<ProductValidationException>()
            .Which.Failures.Should().ContainSingle(f => f.Field == "Sku");
    }

    [Fact]
    public void Update_WithValidPrice_ChangesPriceAndRefreshesUpdatedAt()
    {
        var product = CreateValidProduct();
        var later = Now.AddDays(1);

        product.Update(name: null, description: null, category: null, price: 24.99m, stockQuantity: null, tags: null, nowUtc: later);

        product.Price.Should().Be(24.99m);
        product.UpdatedAt.Should().Be(later);
        product.CreatedAt.Should().Be(Now, "CreatedAt must never change on update");
    }

    [Fact]
    public void Update_WithNegativePrice_ThrowsAndLeavesOriginalValueUnchanged()
    {
        var product = CreateValidProduct();
        var later = Now.AddDays(1);

        var act = () => product.Update(null, null, null, price: -5m, null, null, later);

        act.Should().Throw<ProductValidationException>();
        product.Price.Should().Be(19.99m);
        product.UpdatedAt.Should().Be(Now, "a rejected update must not refresh UpdatedAt");
    }

    [Fact]
    public void Update_WithFieldNotSupplied_LeavesItUnchanged()
    {
        var product = CreateValidProduct();

        product.Update(name: "New Name", description: null, category: null, price: null, stockQuantity: null, tags: null, nowUtc: Now.AddDays(1));

        product.Name.Should().Be("New Name");
        product.Description.Should().Be("Ergonomic wireless mouse");
    }
}
