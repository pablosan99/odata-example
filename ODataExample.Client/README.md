# OData Example API - Console Client

A comprehensive console client demonstrating how to consume an OData API using Simple.OData.Client library in .NET 9.

## Overview

This console application showcases all major OData operations:
- **Query Operations**: GET, filtering, sorting, pagination, expansion, selection
- **CRUD Operations**: Create, Read, Update (PUT), Patch (PATCH), Delete
- **Custom Actions & Functions**: Invoking server-side operations
- **Category Management**: Working with related entities

## Prerequisites

- .NET 9 SDK
- Running instance of ODataExample API (see main project README)

## Getting Started

### 1. Start the API

First, ensure the OData API is running:

```bash
cd ../ODataExample
dotnet run
```

The API should be available at `https://localhost:5234/odata`

### 2. Run the Client

In a new terminal:

```bash
cd ODataExample.Client
dotnet run
```

Or specify a custom API URL:

```bash
dotnet run https://localhost:5234/odata
```

### 3. Use the Interactive Menu

The client provides an interactive menu with 19 different operations grouped into:
- Query Operations (1-8)
- Category Operations (9-10)
- CRUD Operations (11-15)
- Custom Actions & Functions (16-19)

## Project Structure

```
ODataExample.Client/
├── Models/
│   ├── Product.cs              # Product model matching API
│   └── Category.cs             # Category model matching API
├── Services/
│   └── ODataService.cs         # OData client wrapper service
├── Program.cs                  # Interactive console application
└── README.md                   # This file
```

## Features Demonstrated

### Query Operations

#### 1. Get All Products
Fetches all products from the API.

```csharp
var products = await odataService.GetAllProductsAsync();
```

**Equivalent OData Query:**
```
GET /odata/Products
```

#### 2. Get Product by ID
Retrieves a single product by its ID.

```csharp
var product = await odataService.GetProductByIdAsync(1);
```

**Equivalent OData Query:**
```
GET /odata/Products(1)
```

#### 3. Filter Products by Price
Gets products where price is greater than a specified amount.

```csharp
var products = await odataService.GetProductsFilteredAsync(100);
```

**Equivalent OData Query:**
```
GET /odata/Products?$filter=price gt 100
```

#### 4. Sort Products by Price
Sorts products by price in ascending or descending order.

```csharp
var products = await odataService.GetProductsSortedByPriceAsync(descending: true);
```

**Equivalent OData Query:**
```
GET /odata/Products?$orderby=price desc
```

#### 5. Pagination
Implements skip/top for paging through results.

```csharp
var products = await odataService.GetProductsWithPaginationAsync(skip: 10, top: 5);
```

**Equivalent OData Query:**
```
GET /odata/Products?$skip=10&$top=5
```

#### 6. Expand (Include Related Data)
Fetches products with their category information included.

```csharp
var products = await odataService.GetProductsWithCategoryAsync();
```

**Equivalent OData Query:**
```
GET /odata/Products?$expand=category
```

#### 7. Select (Projection)
Retrieves only specific fields (Id, Name, Price).

```csharp
var products = await odataService.GetProductsWithSelectAsync();
```

**Equivalent OData Query:**
```
GET /odata/Products?$select=id,name,price
```

#### 8. Search by Name
Filters products containing a search term in their name.

```csharp
var products = await odataService.SearchProductsByNameAsync("Laptop");
```

**Equivalent OData Query:**
```
GET /odata/Products?$filter=contains(name,'Laptop')
```

### CRUD Operations

#### 11. Create Product (POST)
Creates a new product in the system.

```csharp
var product = await odataService.CreateProductAsync(
    name: "New Product",
    description: "Description",
    price: 99.99m,
    stock: 50,
    categoryId: 1
);
```

**Equivalent OData Request:**
```http
POST /odata/Products
Content-Type: application/json

{
  "name": "New Product",
  "description": "Description",
  "price": 99.99,
  "stock": 50,
  "categoryId": 1
}
```

#### 12. Update Product (PUT)
Completely replaces a product's data.

```csharp
var product = await odataService.UpdateProductAsync(
    id: 1,
    name: "Updated Name",
    description: "Updated Description",
    price: 89.99m,
    stock: 100,
    categoryId: 1
);
```

**Equivalent OData Request:**
```http
PUT /odata/Products(1)
Content-Type: application/json

{
  "name": "Updated Name",
  "description": "Updated Description",
  "price": 89.99,
  "stock": 100,
  "categoryId": 1
}
```

#### 13. Patch Product (PATCH)
Partially updates a product (only specified fields).

```csharp
var updates = new Dictionary<string, object>
{
    ["Price"] = 79.99m,
    ["Stock"] = 75
};
var product = await odataService.PatchProductAsync(1, updates);
```

**Equivalent OData Request:**
```http
PATCH /odata/Products(1)
Content-Type: application/json

{
  "price": 79.99,
  "stock": 75
}
```

#### 14. Delete Product
Removes a product from the system.

```csharp
await odataService.DeleteProductAsync(1);
```

**Equivalent OData Request:**
```http
DELETE /odata/Products(1)
```

### Custom Actions & Functions

#### 16. Apply Discount (Action)
Applies a percentage discount to a product's price.

```csharp
var newPrice = await odataService.ApplyDiscountAsync(productId: 1, percentage: 10);
```

**Equivalent OData Request:**
```http
POST /odata/Products(1)/Discount
Content-Type: application/json

{
  "percentage": 10
}
```

#### 17. Bulk Update Stock (Action)
Adjusts stock levels for all products by a specified amount.

```csharp
var updatedCount = await odataService.BulkUpdateStockAsync(quantity: 50);
```

**Equivalent OData Request:**
```http
POST /odata/Products/BulkUpdateStock
Content-Type: application/json

{
  "quantity": 50
}
```

#### 18. Get Expensive Products (Function)
Retrieves products meeting a minimum price threshold.

```csharp
var products = await odataService.GetExpensiveProductsAsync(minPrice: 100);
```

**Equivalent OData Request:**
```http
GET /odata/Products/GetExpensiveProducts(minPrice=100)
```

#### 19. Get Category Product Count (Function)
Gets the count of products in a specific category.

```csharp
var count = await odataService.GetCategoryProductCountAsync(categoryId: 1);
```

**Equivalent OData Request:**
```http
GET /odata/Categories(1)/GetProductCount()
```

## Code Architecture

### ODataService Class

The `ODataService` class wraps the Simple.OData.Client library and provides:
- Type-safe methods for all operations
- Console logging for transparency
- Error handling
- Connection testing

Key configuration:
```csharp
var settings = new ODataClientSettings(new Uri(baseUrl))
{
    IgnoreResourceNotFoundException = true,
    IgnoreUnmappedProperties = true,
    OnTrace = (message, args) => Console.WriteLine($"[OData Trace] {string.Format(message, args)}")
};
```

### Models

The client defines its own models (`Product`, `Category`) that match the API's structure. This approach:
- Keeps the client independent of the API implementation
- Allows for client-specific customizations
- Maintains loose coupling

## Dependencies

- **Simple.OData.Client** (v6.0.1) - User-friendly OData client library
  - Provides fluent API for building OData queries
  - Handles all OData protocol details
  - Supports both typed and untyped operations

- **Microsoft.Extensions.Http** (v9.0.10) - HTTP client factory
  - Used by Simple.OData.Client for HTTP operations

## Best Practices Demonstrated

1. **Async/Await**: All operations are fully asynchronous
2. **Error Handling**: Try-catch blocks with user-friendly error messages
3. **Connection Testing**: Validates API availability before operations
4. **Console Feedback**: Clear logging of all operations
5. **Input Validation**: Validates user input before making API calls
6. **Separation of Concerns**: Service layer separate from UI logic
7. **Type Safety**: Strongly-typed models and methods

## Troubleshooting

### Connection Failed

**Problem**: Cannot connect to the API

**Solutions**:
1. Ensure the API is running: `cd ../ODataExample && dotnet run`
2. Verify the URL is correct (default: `https://localhost:5234/odata`)
3. Check for SSL certificate issues (run `dotnet dev-certs https --trust`)

### OData V4 Adapter Error

**Problem**: "Unable to load OData adapter from assembly Simple.OData.Client.V4.Adapter"

**Solution**: This issue has been fixed with multiple approaches:

**1. Project Configuration** - The `.csproj` file includes:
```xml
<CopyLocalLockFileAssemblies>true</CopyLocalLockFileAssemblies>
```
This ensures all OData adapter DLLs are copied to the output directory.

**2. Explicit Assembly Loading** - The `ODataService` constructor now explicitly loads the V4 adapter:
```csharp
var adapterPath = Path.Combine(AppContext.BaseDirectory, "Simple.OData.Client.V4.Adapter.dll");
if (File.Exists(adapterPath))
{
    Assembly.LoadFrom(adapterPath);
    Console.WriteLine("[OData] V4 Adapter loaded successfully");
}
```

When you run the client, you should see the message:
```
[OData] V4 Adapter loaded successfully
```

**If you still encounter this error:**
1. Clean and rebuild: `dotnet clean && dotnet build`
2. Delete `bin` and `obj` folders: `rm -rf bin obj && dotnet restore && dotnet build`
3. Verify the DLL exists: `ls bin/Debug/net9.0/Simple.OData.Client.V4.Adapter.dll`
4. Check the console output for "[OData] V4 Adapter loaded successfully" message

### "Must be a relative URI" Error

**Problem**: "System.ArgumentException: Must be a relative URI (Parameter 'relativeUri')"

**Solution**: This issue has been fixed. The ODataService now correctly configures the HttpClient with a BaseAddress and passes a relative URI to ODataClientSettings:
```csharp
var httpClient = new HttpClient(new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
})
{
    BaseAddress = new Uri(_baseUrl)
};

var settings = new ODataClientSettings(httpClient, new Uri(string.Empty, UriKind.Relative));
```
If you encounter this error, ensure you're using the latest version of the code.

### 404 Not Found

**Problem**: Product or category not found

**Solutions**:
1. Verify the ID exists using "Get All" operations first
2. Remember: In-memory database resets when API restarts
3. Check if the entity was previously deleted

### Validation Errors

**Problem**: API returns 400 Bad Request

**Solutions**:
1. Check that required fields are provided
2. Verify category ID exists before creating products
3. Ensure price and stock values are positive

## Extending the Client

### Adding New Operations

1. **Add method to ODataService.cs**:
```csharp
public async Task<Product> YourNewMethodAsync(int id)
{
    return await _client
        .For<Product>("Products")
        // ... your query logic
        .FindEntryAsync();
}
```

2. **Add menu option in Program.cs**:
```csharp
case "20":
    await YourNewOperation();
    break;
```

3. **Implement handler**:
```csharp
static async Task YourNewOperation()
{
    // Get user input
    // Call service method
    // Display results
}
```

### Adding New Models

1. Create model class in `Models/` directory
2. Ensure properties match API entity
3. Add navigation properties for relationships
4. Update `ODataService` to include methods for new entity

## Performance Considerations

- **Pagination**: Use `$top` and `$skip` for large datasets
- **Selection**: Use `$select` to fetch only needed fields
- **Expansion**: Use `$expand` judiciously (can increase response size)
- **Filtering**: Filter server-side with `$filter` instead of client-side

## Sample Session

```
==============================================
  OData Example API - Console Client
==============================================

Connecting to: https://localhost:5234/odata
Testing connection...
Connection successful!

Enter your choice: 1
Fetching all products...
Retrieved 18 product(s):

  ID: 1
  Name: Laptop Pro 15
  Description: High-performance laptop with 15-inch display
  Price: $1299.99
  Stock: 25
  Created: 2024-01-02

  ...

Press any key to continue...
```

## Additional Resources

- [Simple.OData.Client Documentation](https://github.com/simple-odata-client/Simple.OData.Client)
- [OData Protocol](https://www.odata.org/documentation/)
- [OData Query Options](https://www.odata.org/getting-started/basic-tutorial/#queryData)
- [Main API Documentation](../ODataExample/README.md)

## License

This is a sample project for educational purposes.
