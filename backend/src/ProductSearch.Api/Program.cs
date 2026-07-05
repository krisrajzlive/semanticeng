using HealthChecks.MongoDb;
using Microsoft.Extensions.Options;
using ProductSearch.Api.Middleware;
using ProductSearch.Application.Products.Commands;
using ProductSearch.Application.Products.Queries;
using ProductSearch.Domain.Repositories;
using ProductSearch.Infrastructure.Mongo;
using ProductSearch.Infrastructure.Repositories;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console(new Serilog.Formatting.Json.JsonFormatter()));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "Product Search Microservice API",
        Version = "v1"
    });
});

builder.Services.Configure<MongoDbSettings>(builder.Configuration.GetSection(MongoDbSettings.SectionName));
builder.Services.AddSingleton<MongoDbContext>();
builder.Services.AddSingleton<MongoIndexInitializer>();
builder.Services.AddScoped<IProductRepository, MongoProductRepository>();
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddScoped<CreateProductHandler>();
builder.Services.AddScoped<UpdateProductHandler>();
builder.Services.AddScoped<DeleteProductHandler>();
builder.Services.AddScoped<GetProductByIdHandler>();
builder.Services.AddScoped<SearchProductsHandler>();

var mongoConnectionString = builder.Configuration.GetSection(MongoDbSettings.SectionName)["ConnectionString"]
    ?? "mongodb://localhost:27017";

builder.Services.AddHealthChecks()
    .AddMongoDb(sp => new MongoDB.Driver.MongoClient(mongoConnectionString), name: "mongodb");

var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:5173" };

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy
        .WithOrigins(corsOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var indexInitializer = scope.ServiceProvider.GetRequiredService<MongoIndexInitializer>();
    await indexInitializer.EnsureIndexesAsync();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseCors();

app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

// Exposed for WebApplicationFactory<Program> in integration tests. The
// top-level statements' implicit Program class lives in the global
// namespace, so this partial declaration must too (not inside a named
// namespace) or WebApplicationFactory<Program> resolves to an empty class.
public partial class Program
{
}
