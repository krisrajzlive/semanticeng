using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Testcontainers.MongoDb;

namespace ProductSearch.IntegrationTests.TestSupport;

/// <summary>
/// Runs the real API against a real, ephemeral MongoDB container (constitution
/// Principle II rationale: mocking Mongo query/aggregation semantics risks
/// false-positive tests). Shared across the whole test run via the "api"
/// collection to avoid paying container-startup cost per test class.
/// </summary>
public sealed class ProductSearchApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MongoDbContainer _mongoContainer = new MongoDbBuilder("mongo:7")
        .Build();

    public async Task InitializeAsync()
    {
        await _mongoContainer.StartAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, configBuilder) =>
        {
            configBuilder.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["MongoDb:ConnectionString"] = _mongoContainer.GetConnectionString(),
                ["MongoDb:DatabaseName"] = "catalog_test"
            });
        });
    }

    public new async Task DisposeAsync()
    {
        await _mongoContainer.DisposeAsync();
    }
}

[CollectionDefinition("api")]
public sealed class ApiCollection : ICollectionFixture<ProductSearchApiFactory>
{
}
