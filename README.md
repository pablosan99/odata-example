# ASP.NET Core OData Example API

A comprehensive sample project demonstrating OData capabilities in ASP.NET Core 9 with Entity Framework Core in-memory database.

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Project Structure](#project-structure)
- [Domain Model](#domain-model)
- [OData Query Examples](#odata-query-examples)
  - [Basic Queries](#basic-queries)
  - [Filtering](#filtering)
  - [Sorting](#sorting)
  - [Pagination](#pagination)
  - [Projection (Select)](#projection-select)
  - [Expand (Include Related Data)](#expand-include-related-data)
  - [Count](#count)
  - [Advanced Queries](#advanced-queries)
- [CRUD Operations](#crud-operations)
- [Custom OData Actions](#custom-odata-actions)
- [Custom OData Functions](#custom-odata-functions)
- [API Documentation](#api-documentation)
- [Console Client](#console-client)
- [Testing with Tools](#testing-with-tools)

## Overview

This project demonstrates a fully functional OData v4 API built with ASP.NET Core 9, showcasing:
- Product and Category management with one-to-many relationships
- Full OData query capabilities
- CRUD operations (Create, Read, Update, Delete)
- Custom OData actions and functions
- In-memory database using Entity Framework Core
- Microsoft OpenAPI (.NET 9) with Scalar UI documentation

## Features

### OData Query Options
- `$select` - Projection (choose specific fields)
- `$filter` - Filtering with complex conditions
- `$orderby` - Sorting
- `$top` - Limit results
- `$skip` - Skip results (pagination)
- `$count` - Get count of results
- `$expand` - Include related entities
- `$search` - Full-text search (basic)

### CRUD Operations
- GET (single and collection)
- POST (create)
- PUT (full update)
- PATCH (partial update)
- DELETE

### Custom Actions & Functions
- **Actions**: `Discount`, `BulkUpdateStock`
- **Functions**: `GetExpensiveProducts`, `GetProductCount`

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Optional: [Postman](https://www.postman.com/) or similar API testing tool
- Optional: [Visual Studio 2022](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)

## Getting Started

### 1. Clone or Download the Project

```bash
cd ODataExample
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Run the Application

```bash
dotnet run
```

The API will start on `https://localhost:5001` (HTTPS) and `http://localhost:5000` (HTTP).

### 4. Access API Documentation

Open your browser and navigate to: `https://localhost:5001`

The root URL displays a welcome page with links to:
- **Scalar UI** - Interactive API documentation at `https://localhost:5001/scalar/v1`
- **OpenAPI Spec** - JSON specification at `https://localhost:5001/openapi/v1.json`
- **OData Endpoints** - Direct links to OData endpoints

## Project Structure

```
ODataExample/                        # Main Solution
├── ODataExample/                    # API Project
│   ├── Controllers/
│   │   ├── ProductsController.cs       # OData controller for products
│   │   └── CategoriesController.cs     # OData controller for categories
│   ├── Data/
│   │   └── ApplicationDbContext.cs     # EF Core DbContext with seeding
│   ├── DTOs/
│   │   ├── CreateProductDto.cs         # DTO for creating products
│   │   ├── UpdateProductDto.cs         # DTO for updating products
│   │   ├── CreateCategoryDto.cs        # DTO for creating categories
│   │   └── UpdateCategoryDto.cs        # DTO for updating categories
│   ├── Models/
│   │   ├── Product.cs                  # Product entity
│   │   └── Category.cs                 # Category entity
│   └── Program.cs                      # Application configuration
│
├── ODataExample.Client/             # Console Client Project
│   ├── Models/
│   │   ├── Product.cs                  # Client-side product model
│   │   └── Category.cs                 # Client-side category model
│   ├── Services/
│   │   └── ODataService.cs             # OData client service wrapper
│   ├── Program.cs                      # Interactive console application
│   └── README.md                       # Client documentation
│
├── README.md                        # Main documentation (this file)
├── QUICKSTART.md                    # Quick start guide
└── MIGRATION_TO_OPENAPI.md          # OpenAPI migration notes
```

## Domain Model

### Category
```csharp
{
  "id": 1,
  "name": "Electronics",
  "description": "Electronic devices and gadgets",
  "products": []  // Collection of related products
}
```

### Product
```csharp
{
  "id": 1,
  "name": "Laptop Pro 15",
  "description": "High-performance laptop",
  "price": 1299.99,
  "stock": 25,
  "createdDate": "2024-01-01T00:00:00Z",
  "categoryId": 1,
  "category": { }  // Related category
}
```

## OData Query Examples

Base URL: `https://localhost:5001/odata`

### Basic Queries

#### Get all products
```http
GET /odata/Products
```

#### Get all categories
```http
GET /odata/Categories
```

#### Get a specific product by ID
```http
GET /odata/Products(1)
```

#### Get a specific category by ID
```http
GET /odata/Categories(1)
```

### Filtering

OData supports rich filtering with logical operators (`eq`, `ne`, `gt`, `lt`, `ge`, `le`, `and`, `or`, `not`) and functions.

#### Products with price greater than 100
```http
GET /odata/Products?$filter=price gt 100
```

#### Products in a specific category
```http
GET /odata/Products?$filter=categoryId eq 1
```

#### Products with stock less than 50
```http
GET /odata/Products?$filter=stock lt 50
```

#### Products with name containing "Laptop"
```http
GET /odata/Products?$filter=contains(name, 'Laptop')
```

#### Products with price between 50 and 200
```http
GET /odata/Products?$filter=price ge 50 and price le 200
```

#### Products in Electronics category with price greater than 100
```http
GET /odata/Products?$filter=categoryId eq 1 and price gt 100
```

#### Categories with name starting with "B"
```http
GET /odata/Categories?$filter=startswith(name, 'B')
```

### Sorting

#### Products sorted by price (ascending)
```http
GET /odata/Products?$orderby=price
```

#### Products sorted by price (descending)
```http
GET /odata/Products?$orderby=price desc
```

#### Products sorted by category, then by name
```http
GET /odata/Products?$orderby=categoryId, name
```

#### Products sorted by stock descending, then by price ascending
```http
GET /odata/Products?$orderby=stock desc, price asc
```

### Pagination

#### Get first 5 products
```http
GET /odata/Products?$top=5
```

#### Skip first 10 products
```http
GET /odata/Products?$skip=10
```

#### Get products 11-20 (pagination)
```http
GET /odata/Products?$skip=10&$top=10
```

### Projection (Select)

Choose specific fields to return (reduces payload size).

#### Get only product names and prices
```http
GET /odata/Products?$select=name,price
```

#### Get product ID, name, and stock
```http
GET /odata/Products?$select=id,name,stock
```

#### Get category names only
```http
GET /odata/Categories?$select=name
```

### Expand (Include Related Data)

Include related entities in the response.

#### Get products with their categories
```http
GET /odata/Products?$expand=category
```

#### Get categories with all their products
```http
GET /odata/Categories?$expand=products
```

#### Get products with category, selecting specific fields
```http
GET /odata/Products?$expand=category($select=name)&$select=name,price
```

#### Get specific category with all its products
```http
GET /odata/Categories(1)?$expand=products
```

### Count

Get the total count of results.

#### Get count of all products
```http
GET /odata/Products/$count
```

#### Get products with count in metadata
```http
GET /odata/Products?$count=true
```

#### Get count of filtered products
```http
GET /odata/Products/$count?$filter=price gt 100
```

### Advanced Queries

#### Complex filtering with multiple conditions
```http
GET /odata/Products?$filter=(categoryId eq 1 or categoryId eq 2) and price lt 500
```

#### Combined query with filter, sort, pagination, and select
```http
GET /odata/Products?$filter=price gt 50&$orderby=price desc&$top=5&$select=name,price,stock
```

#### Get expensive electronics with category info
```http
GET /odata/Products?$filter=categoryId eq 1 and price gt 200&$expand=category&$orderby=price desc
```

#### Get products created after a specific date
```http
GET /odata/Products?$filter=createdDate gt 2024-01-10T00:00:00Z
```

## CRUD Operations

### Create a Product

```http
POST /odata/Products
Content-Type: application/json

{
  "name": "New Laptop",
  "description": "Latest model",
  "price": 1599.99,
  "stock": 10,
  "categoryId": 1
}
```

### Create a Category

```http
POST /odata/Categories
Content-Type: application/json

{
  "name": "Toys",
  "description": "Children's toys and games"
}
```

### Update a Product (PUT - Full Update)

```http
PUT /odata/Products(1)
Content-Type: application/json

{
  "name": "Updated Laptop",
  "description": "Updated description",
  "price": 1399.99,
  "stock": 20,
  "categoryId": 1
}
```

### Partial Update (PATCH)

```http
PATCH /odata/Products(1)
Content-Type: application/json

{
  "price": 1299.99,
  "stock": 15
}
```

### Delete a Product

```http
DELETE /odata/Products(1)
```

### Delete a Category

```http
DELETE /odata/Categories(1)
```

**Note**: Categories with existing products cannot be deleted (business rule).

## Custom OData Actions

Actions perform operations that may have side effects (like modifying data).

### 1. Discount Action

Apply a percentage discount to a specific product.

```http
POST /odata/Products(1)/Discount
Content-Type: application/json

{
  "percentage": 10
}
```

**Response**: Returns the new discounted price.

```json
149.99
```

### 2. BulkUpdateStock Action

Adjust stock for all products by a specified quantity.

```http
POST /odata/Products/BulkUpdateStock
Content-Type: application/json

{
  "quantity": 10
}
```

**Response**: Returns the number of products updated.

```json
18
```

**Negative quantities** are also supported (to reduce stock):

```http
POST /odata/Products/BulkUpdateStock
Content-Type: application/json

{
  "quantity": -5
}
```

## Custom OData Functions

Functions perform read-only operations and can be composable with other OData queries.

### 1. GetExpensiveProducts Function

Get all products with price greater than or equal to a specified minimum.

```http
GET /odata/Products/GetExpensiveProducts(minPrice=100)
```

This function is **composable**, meaning you can use OData query options:

```http
GET /odata/Products/GetExpensiveProducts(minPrice=100)?$orderby=price desc&$top=5
```

### 2. GetProductCount Function

Get the count of products in a specific category.

```http
GET /odata/Categories(1)/GetProductCount()
```

**Response**:
```json
5
```

## API Documentation

### Scalar UI (Interactive Documentation)

The project uses Microsoft's native OpenAPI support (.NET 9) with Scalar UI for interactive documentation. When running the application, navigate to:

**Main page**: `https://localhost:5001`
**Scalar UI**: `https://localhost:5001/scalar/v1`

Scalar UI provides:
- Modern, interactive API documentation
- Request/response examples with syntax highlighting
- Built-in API testing capabilities
- Schema definitions and examples
- Beautiful, developer-friendly interface

### OpenAPI Specification

Access the raw OpenAPI specification:

```
https://localhost:5001/openapi/v1.json
```

You can import this specification into tools like Postman, Insomnia, or any OpenAPI-compatible client.

### OData Metadata

View the complete OData metadata document:

```http
GET /odata/$metadata
```

This returns an XML document describing all entity types, properties, actions, and functions.

## Console Client

The project includes a fully-featured console client application (`ODataExample.Client`) that demonstrates how to consume the OData API programmatically.

### Features

The console client showcases:
- All OData query operations (filter, sort, pagination, expand, select)
- Full CRUD operations (Create, Read, Update, Patch, Delete)
- Custom OData actions and functions
- Interactive menu-driven interface
- Type-safe API consumption using Simple.OData.Client

### Running the Client

1. **Start the API** (in one terminal):
   ```bash
   cd ODataExample
   dotnet run
   ```

2. **Run the Client** (in another terminal):
   ```bash
   cd ../ODataExample.Client
   dotnet run
   ```

3. **Use the Interactive Menu**: Choose from 19 different operations to test all API capabilities

### Example Operations

The client provides menu options for:
- **Query Operations**: Get all products, filter by price, sort, paginate, expand relations
- **Category Operations**: Get categories, view products by category
- **CRUD Operations**: Create, update (PUT/PATCH), delete products and categories
- **Custom Actions**: Apply discounts, bulk update stock
- **Custom Functions**: Get expensive products, get product counts

### Documentation

For complete client documentation, see: [ODataExample.Client/README.md](ODataExample.Client/README.md)

The client README includes:
- Detailed code examples for each operation
- Equivalent OData HTTP requests
- Architecture explanation
- Troubleshooting guide
- Extension guidelines

### Code Example

```csharp
// Example: Get products with price > $100, sorted by price
var products = await odataService.GetProductsFilteredAsync(minPrice: 100);

// Example: Create a new product
var newProduct = await odataService.CreateProductAsync(
    name: "New Laptop",
    description: "Latest model",
    price: 1599.99m,
    stock: 10,
    categoryId: 1
);

// Example: Apply 15% discount
var newPrice = await odataService.ApplyDiscountAsync(productId: 1, percentage: 15);
```

## Testing with Tools

### Using ODataExample.http (Recommended)

The project includes a comprehensive `.http` file with **100+ ready-to-use examples** covering all OData operations.

**Location**: `ODataExample.http` in the project root

**Requirements**:
- Visual Studio Code with [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) extension
- OR any tool that supports `.http` files (JetBrains IDEs, etc.)

**Features**:
- ✅ All query options ($filter, $orderby, $top, $skip, $select, $expand, $count)
- ✅ CRUD operations (GET, POST, PUT, PATCH, DELETE)
- ✅ Custom actions and functions
- ✅ Complex query combinations
- ✅ Error testing scenarios
- ✅ Organized by category with descriptions

**Usage in VS Code**:
1. Install the REST Client extension
2. Open `ODataExample.http`
3. Click **"Send Request"** above any request
4. View response in a new tab

**Example requests included**:
```http
### Get all products
GET https://localhost:5234/odata/Products

### Filter products by price
GET https://localhost:5234/odata/Products?$filter=price gt 100

### Create a new product
POST https://localhost:5234/odata/Products
Content-Type: application/json

{
  "name": "New Product",
  "price": 99.99,
  "stock": 50,
  "categoryId": 1
}

### Apply discount
POST https://localhost:5234/odata/Products(1)/Discount
Content-Type: application/json

{
  "percentage": 15
}
```

### Using cURL

```bash
# Get all products
curl -X GET "https://localhost:5001/odata/Products" -H "accept: application/json"

# Get filtered products
curl -X GET "https://localhost:5001/odata/Products?\$filter=price gt 100" -H "accept: application/json"

# Create a product
curl -X POST "https://localhost:5001/odata/Products" \
  -H "Content-Type: application/json" \
  -d '{"name":"Test Product","description":"Test","price":99.99,"stock":10,"categoryId":1}'

# Apply discount
curl -X POST "https://localhost:5001/odata/Products(1)/Discount" \
  -H "Content-Type: application/json" \
  -d '{"percentage":15}'
```

**Note**: In bash/zsh, you need to escape the `$` in query parameters with `\$`.

### Using PowerShell

```powershell
# Get all products
Invoke-RestMethod -Uri "https://localhost:5001/odata/Products" -Method Get

# Get filtered products
Invoke-RestMethod -Uri "https://localhost:5001/odata/Products?`$filter=price gt 100" -Method Get

# Create a product
$body = @{
    name = "Test Product"
    description = "Test"
    price = 99.99
    stock = 10
    categoryId = 1
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:5001/odata/Products" -Method Post -Body $body -ContentType "application/json"
```

**Note**: In PowerShell, you need to escape the `$` in query parameters with `` ` ``.

### Using Postman

1. Import the API by pasting the OpenAPI JSON URL: `https://localhost:5001/openapi/v1.json`
2. Create a new collection for OData queries
3. Test all endpoints with different query parameters
4. Save common queries for reuse

**Alternative**: Use the **Scalar UI** at `https://localhost:5001/scalar/v1` for built-in testing without additional tools.

## Sample Data

The application comes pre-seeded with:

### Categories (5)
1. Electronics
2. Books
3. Clothing
4. Home & Garden
5. Sports & Outdoors

### Products (18)
- 5 Electronics items (Laptop, Mouse, Monitor, Keyboard, Headphones)
- 3 Books (Clean Code, Design Patterns, Pragmatic Programmer)
- 3 Clothing items (T-Shirt, Jeans, Jacket)
- 3 Home & Garden items (Desk Lamp, Tool Set, Plant Pot)
- 4 Sports items (Yoga Mat, Tent, Running Shoes, Water Bottle)

All data is stored in-memory and resets when the application restarts.

## Common OData Query Patterns

### Search and Filter Pattern
```http
# Find affordable electronics
GET /odata/Products?$filter=categoryId eq 1 and price lt 100&$orderby=price
```

### Pagination Pattern
```http
# Page 2 with 10 items per page
GET /odata/Products?$skip=10&$top=10&$count=true
```

### Master-Detail Pattern
```http
# Get category with all its products
GET /odata/Categories(1)?$expand=products($orderby=price)
```

### Reporting Pattern
```http
# Get product summary for reporting
GET /odata/Products?$select=name,price,stock&$orderby=categoryId,name
```

## Tips and Best Practices

1. **Use `$count=true`** for pagination to know total records
2. **Use `$select`** to reduce payload size and improve performance
3. **Use `$top`** to limit results and prevent large responses
4. **Combine `$expand` with `$select`** for optimized related data queries
5. **Test queries in Swagger UI** before implementing in client applications
6. **Check OData metadata** (`/odata/$metadata`) to understand available entities and operations
7. **Use parentheses** in complex filters for clarity: `(a or b) and c`

## Resources

- [OData.org](https://www.odata.org/) - Official OData website
- [ASP.NET Core OData](https://learn.microsoft.com/en-us/odata/webapi-8/overview) - Microsoft documentation
- [OData Query Options](https://www.odata.org/getting-started/basic-tutorial/#queryData) - Query tutorial
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/) - EF Core documentation

## License

This is a sample project for educational purposes.
