# Quick Start Guide

This guide will help you get up and running with the OData Example API in under 5 minutes.

## 1. Run the Application

```bash
cd ODataExample
dotnet run
```

The API will start at `https://localhost:5001`

## 2. Open API Documentation

Navigate to: **https://localhost:5001**

You'll see a welcome page with links to:
- **Scalar UI** at `/scalar/v1` - Modern interactive API documentation
- **OpenAPI Spec** at `/openapi/v1.json` - JSON specification
- **OData Endpoints** - Direct links to data endpoints

Click on **"Interactive API Documentation (Scalar UI)"** to explore and test all endpoints.

## 3. Try Your First OData Query

### Get All Products
```
GET https://localhost:5001/odata/Products
```

### Get Products with Price > 100
```
GET https://localhost:5001/odata/Products?$filter=price gt 100
```

### Get Top 5 Most Expensive Products
```
GET https://localhost:5001/odata/Products?$orderby=price desc&$top=5
```

### Get Products with Their Categories
```
GET https://localhost:5001/odata/Products?$expand=category
```

### Get Only Product Names and Prices
```
GET https://localhost:5001/odata/Products?$select=name,price
```

## 4. Test Custom Actions

### Apply a 10% Discount to Product 1
```http
POST https://localhost:5001/odata/Products(1)/Discount
Content-Type: application/json

{
  "percentage": 10
}
```

### Add 50 units to all products
```http
POST https://localhost:5001/odata/Products/BulkUpdateStock
Content-Type: application/json

{
  "quantity": 50
}
```

## 5. Test Custom Functions

### Get Products Costing $100 or More
```
GET https://localhost:5001/odata/Products/GetExpensiveProducts(minPrice=100)
```

### Get Product Count for Category 1
```
GET https://localhost:5001/odata/Categories(1)/GetProductCount()
```

## 6. Create a New Product

```http
POST https://localhost:5001/odata/Products
Content-Type: application/json

{
  "name": "My New Product",
  "description": "This is a test product",
  "price": 99.99,
  "stock": 50,
  "categoryId": 1
}
```

## Common Query Parameters

| Parameter | Description | Example |
|-----------|-------------|---------|
| `$filter` | Filter results | `?$filter=price gt 50` |
| `$orderby` | Sort results | `?$orderby=name` |
| `$top` | Limit results | `?$top=10` |
| `$skip` | Skip results | `?$skip=5` |
| `$select` | Choose fields | `?$select=name,price` |
| `$expand` | Include related data | `?$expand=category` |
| `$count` | Include count | `?$count=true` |

## Filter Operators

| Operator | Description | Example |
|----------|-------------|---------|
| `eq` | Equal | `price eq 100` |
| `ne` | Not equal | `price ne 100` |
| `gt` | Greater than | `price gt 100` |
| `ge` | Greater or equal | `price ge 100` |
| `lt` | Less than | `price lt 100` |
| `le` | Less or equal | `price le 100` |
| `and` | Logical AND | `price gt 50 and price lt 200` |
| `or` | Logical OR | `categoryId eq 1 or categoryId eq 2` |
| `not` | Logical NOT | `not contains(name, 'test')` |

## Filter Functions

| Function | Description | Example |
|----------|-------------|---------|
| `contains(field, 'value')` | Contains substring | `contains(name, 'Laptop')` |
| `startswith(field, 'value')` | Starts with | `startswith(name, 'A')` |
| `endswith(field, 'value')` | Ends with | `endswith(name, 'Pro')` |

## Next Steps

For complete documentation and advanced examples, see [README.md](README.md)

## Troubleshooting

### Port Already in Use
If port 5001 is already in use, you can change it in `Properties/launchSettings.json` or run:
```bash
dotnet run --urls "https://localhost:7001;http://localhost:7000"
```

### SSL Certificate Issues
If you get SSL warnings, trust the development certificate:
```bash
dotnet dev-certs https --trust
```

### Data Not Showing
The application uses an in-memory database that's seeded on startup. If you don't see data, restart the application.

## Pre-Seeded Data

The database includes:
- **5 Categories**: Electronics, Books, Clothing, Home & Garden, Sports & Outdoors
- **18 Products**: Various items across all categories with realistic prices and stock levels

All changes are temporary and reset when you restart the application.
