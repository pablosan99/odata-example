using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.OData.ModelBuilder;
using ODataExample.Data;
using ODataExample.Models;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Configure Entity Framework Core with In-Memory Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("ODataExampleDb"));

// Configure OData
var modelBuilder = new ODataConventionModelBuilder();
modelBuilder.EntitySet<Product>("Products");
modelBuilder.EntitySet<Category>("Categories");

// Configure custom OData actions
var discountAction = modelBuilder.EntityType<Product>().Action("Discount");
discountAction.Parameter<decimal>("percentage");
discountAction.Returns<decimal>();

var bulkUpdateStockAction = modelBuilder.EntityType<Product>().Collection.Action("BulkUpdateStock");
bulkUpdateStockAction.Parameter<int>("quantity");
bulkUpdateStockAction.Returns<int>();

// Configure custom OData functions
var expensiveProductsFunction = modelBuilder.EntityType<Product>().Collection.Function("GetExpensiveProducts");
expensiveProductsFunction.Parameter<decimal>("minPrice");
expensiveProductsFunction.ReturnsFromEntitySet<Product>("Products");

var categoryProductCountFunction = modelBuilder.EntityType<Category>().Function("GetProductCount");
categoryProductCountFunction.Returns<int>();

// Add controllers with OData
builder.Services.AddControllers()
    .AddOData(options => options
        .Select()
        .Filter()
        .OrderBy()
        .Expand()
        .Count()
        .SetMaxTop(100)
        .AddRouteComponents("odata", modelBuilder.GetEdmModel()));

// Configure Microsoft OpenAPI (built-in .NET 9)
builder.Services.AddOpenApi();

var app = builder.Build();

// Initialize the database with seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Title = "OData Example API";
        options.Theme = ScalarTheme.Purple;
    });
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapControllers();

// Add a welcome endpoint
app.MapGet("/", () => Results.Content(
    """
    <html>
    <head><title>OData Example API</title></head>
    <body style="font-family: Arial, sans-serif; max-width: 800px; margin: 50px auto; padding: 20px;">
        <h1>OData Example API</h1>
        <p>Welcome to the ASP.NET Core OData Example API with .NET 9 OpenAPI support.</p>
        <h2>Documentation:</h2>
        <ul>
            <li><a href="/scalar/v1"><strong>📖 Interactive API Documentation (Scalar UI)</strong></a></li>
            <li><a href="/openapi/v1.json">OpenAPI Specification (JSON)</a></li>
            <li><a href="/odata/$metadata">OData Metadata</a></li>
        </ul>
        <h2>OData Endpoints:</h2>
        <ul>
            <li><a href="/odata/Products">Products OData Endpoint</a></li>
            <li><a href="/odata/Categories">Categories OData Endpoint</a></li>
        </ul>
        <h2>Quick Start Examples:</h2>
        <ul>
            <li><a href="/odata/Products?$top=5">Top 5 Products</a></li>
            <li><a href="/odata/Products?$filter=price gt 100">Products over $100</a></li>
            <li><a href="/odata/Products?$expand=category">Products with Categories</a></li>
        </ul>
        <p>For complete documentation, see the README.md file.</p>
    </body>
    </html>
    """, "text/html"))
    .ExcludeFromDescription();

app.Run();
