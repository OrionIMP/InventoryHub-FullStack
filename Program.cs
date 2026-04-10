var builder = WebApplication.CreateBuilder(args);

// OPTIMIZATION: Adding CORS policy to allow frontend access
builder.Services.AddCors(options => {
    options.AddPolicy("AllowFrontend",
        policy => policy.WithOrigins("http://127.0.0.1:5500") // Change to your frontend URL
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

var app = builder.Build();
app.UseCors("AllowFrontend");

// JSON Data Model
List<Product> inventory = new() {
    new Product(1, "Laptop", "Electronics", 1200.00m, 15),
    new Product(2, "Desk Chair", "Furniture", 150.00m, 40)
};

// GET Endpoint for Integration
app.MapGet("/api/inventory", () => Results.Ok(inventory));

app.Run();

// 5pts: JSON Structure Definition
public record Product(int Id, string Name, string Category, decimal Price, int Stock);
