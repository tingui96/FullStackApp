// InventoryHub - ServerApp (Minimal API Back-End)
// Copilot assisted: CORS configuration, structured JSON response design,
// and output caching for performance optimization.

using Microsoft.AspNetCore.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// CORS: allows the Blazor WASM client to call this API cross-origin.
// Copilot suggested AllowAnyOrigin for development; restrict in production.
builder.Services.AddCors();

// Output caching: reduces server load by caching GET responses.
// Copilot identified this as a key optimization for static product data.
builder.Services.AddOutputCache();

// Configure JSON serialization globally for consistent camelCase responses.
builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

var app = builder.Build();

app.UseCors(policy =>
    policy.AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader());

app.UseOutputCache();

// Structured JSON response: wraps product array in an ApiResponse envelope
// with metadata (totalCount, timestamp). Copilot generated this pattern
// to provide richer API responses for the front-end.
app.MapGet("/api/productlist", () =>
{
    var products = new[]
    {
        new Product(1, "Laptop", 1200.50m, 25, "Electronics"),
        new Product(2, "Headphones", 50.00m, 100, "Accessories"),
        new Product(3, "Keyboard", 75.00m, 50, "Peripherals"),
        new Product(4, "Monitor", 350.00m, 15, "Electronics"),
        new Product(5, "Mouse", 25.00m, 200, "Peripherals")
    };

    return Results.Ok(new ApiResponse<Product[]>(
        Data: products,
        TotalCount: products.Length,
        Timestamp: DateTime.UtcNow
    ));
})
.CacheOutput(p => p.Expire(TimeSpan.FromMinutes(5)));

// Health check endpoint for monitoring.
app.MapGet("/api/health", () => Results.Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow }));

app.Run();

// Structured models using records for immutability and conciseness.
// Copilot recommended records over classes for API response DTOs.
record Product(int Id, string Name, decimal Price, int Stock, string Category);

record ApiResponse<T>(T Data, int TotalCount, DateTime Timestamp);
