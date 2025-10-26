var builder = WebApplication.CreateBuilder(args);

// Enable CORS for development
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Apply CORS policy
app.UseCors("AllowAll");

// ✅ In-memory cache for product list
// Copilot suggested caching to reduce redundant object creation and improve performance
var cachedProducts = new[]
{
    new
    {
        Id = 1,
        Name = "Laptop",
        Price = 1200.50,
        Stock = 25,
        Category = new { Id = 101, Name = "Electronics" }
    },
    new
    {
        Id = 2,
        Name = "Headphones",
        Price = 150.75,
        Stock = 100,
        Category = new { Id = 101, Name = "Electronics" }
    },
    new
    {
        Id = 3,
        Name = "Watch",
        Price = 250.00,
        Stock = 50,
        Category = new { Id = 102, Name = "Accessories" }
    }
};

// ✅ API endpoint returns cached data
// Copilot helped structure this endpoint and validate the JSON format
app.MapGet("/api/productlist", () =>
{
    return Results.Ok(cachedProducts);
});

app.Run();