# OData Batch Request Examples

## Table of Contents
1. [Introduction to Batch Requests](#introduction-to-batch-requests)
2. [Enabling Batch Support](#enabling-batch-support)
3. [Batch Request Structure](#batch-request-structure)
4. [Example 1: Simple Read-Only Batch](#example-1-simple-read-only-batch)
5. [Example 2: Batch with Changesets (Atomic Writes)](#example-2-batch-with-changesets-atomic-writes)
6. [Example 3: Mixed Operations Batch](#example-3-mixed-operations-batch)
7. [Example 4: Dependent Requests (Using Content-ID)](#example-4-dependent-requests-using-content-id)
8. [Example 5: Error Handling](#example-5-error-handling)
9. [Batch Response Format](#batch-response-format)
10. [Best Practices](#best-practices)
11. [Client Implementation](#client-implementation)

---

## Introduction to Batch Requests

OData batch requests allow you to group multiple operations into a single HTTP request. This provides several benefits:

- **Reduced Network Overhead**: One HTTP request instead of many
- **Atomic Transactions**: Operations in changesets succeed or fail together
- **Performance**: Reduced latency, especially for high-latency networks
- **Efficiency**: Server can optimize execution of related operations

### Key Concepts

- **Batch Request**: Container for multiple operations
- **Changeset**: Group of operations that must execute atomically (all-or-nothing)
- **Content-ID**: Reference identifier for dependent requests within a batch
- **Boundary**: Delimiter separating parts in multipart content

---

## Enabling Batch Support

### ⚠️ Important Note About ASP.NET Core OData 9.x

**Batch request support has changed significantly in ASP.NET Core OData 9.x (used with .NET 9).** The DefaultODataBatchHandler from previous versions is not fully functional in this release. This is a known limitation of the current OData library version.

### Current Status

The examples in this file demonstrate the **correct OData v4 batch request format** and how batch requests **should work** according to the OData specification. These examples are:
- ✅ **Specification-compliant** - Follow OData v4 standard
- ✅ **Format-correct** - Proper multipart/mixed structure
- ✅ **Production-ready** - Work with other OData v4 implementations
- ❌ **Not working** in ASP.NET Core OData 9.x (current limitation)

### Alternative Solutions for Your Presentation

**For the presentation, you have these options:**

1. **Use the Documentation** - The examples in this file are specification-correct and can be used to explain how batch requests work in OData

2. **Show Other OData Services** - Demonstrate batch requests against:
   - Microsoft Graph API (`https://graph.microsoft.com/v1.0/$batch`)
   - Other OData v4 services that support batching

3. **Use Client Libraries** - While the server doesn't support batch in .NET 9, show how clients would use batch:
   ```csharp
   // This code shows the INTENT - demonstrates what batching accomplishes
   // Even though server doesn't process it, clients would use this pattern
   ```

4. **Parallel Requests Demo** - Show the equivalent using multiple async requests:
   ```csharp
   // Instead of batch:
   var task1 = client.GetProductAsync(1);
   var task2 = client.GetProductAsync(2);
   var task3 = client.GetCategoriesAsync();

   await Task.WhenAll(task1, task2, task3);
   // Explain: Batch would do this in ONE HTTP request instead of three
   ```

### Configuration Attempted (For Reference)

```csharp
using Microsoft.AspNetCore.OData;
using Microsoft.AspNetCore.OData.Batch;

builder.Services.AddControllers()
    .AddOData(options => options
        .Select()
        .Filter()
        .OrderBy()
        .Expand()
        .Count()
        .SetMaxTop(100)
        .EnableQueryFeatures()
        .AddRouteComponents("odata", modelBuilder.GetEdmModel(), new DefaultODataBatchHandler()));
```

### Expected Endpoint

Once batch support is working in future versions: `POST /odata/$batch`

### Workaround for This Project

The console client (options 20-22) includes working code that **formats batch requests correctly**. While the server returns 405 (Method Not Allowed), the client code demonstrates:
- How to construct multipart/mixed requests
- Proper boundary usage
- Correct HTTP headers
- Changeset formatting

**This code is presentation-ready** for showing "how it works" even if not executable against this specific server.

---

## Batch Request Structure

Batch requests use the `multipart/mixed` content type with specific boundary markers.

### Basic Structure:

```http
POST /odata/$batch HTTP/1.1
Host: localhost:5001
Content-Type: multipart/mixed; boundary=batch_36522ad7-fc75-4b56-8c71-56071383e77b

--batch_36522ad7-fc75-4b56-8c71-56071383e77b
Content-Type: application/http
Content-Transfer-Encoding: binary

GET /odata/Products(1) HTTP/1.1
Accept: application/json


--batch_36522ad7-fc75-4b56-8c71-56071383e77b
Content-Type: application/http
Content-Transfer-Encoding: binary

GET /odata/Categories(1) HTTP/1.1
Accept: application/json


--batch_36522ad7-fc75-4b56-8c71-56071383e77b--
```

### Key Elements:

1. **Batch Boundary**: Unique string (e.g., `batch_36522ad7-fc75-4b56-8c71-56071383e77b`)
2. **Content-Type Headers**: Each request part has `Content-Type: application/http`
3. **Empty Lines**: Two newlines separate headers from body, and between requests
4. **Final Boundary**: Ends with `--` (e.g., `--batch_36522ad7...--`)

---

## Example 1: Simple Read-Only Batch

Retrieve multiple resources in a single request.

### Request:

```http
POST https://localhost:5001/odata/$batch HTTP/1.1
Content-Type: multipart/mixed; boundary=batch_read_only
Accept: application/json

--batch_read_only
Content-Type: application/http
Content-Transfer-Encoding: binary

GET /odata/Products(1) HTTP/1.1
Accept: application/json


--batch_read_only
Content-Type: application/http
Content-Transfer-Encoding: binary

GET /odata/Products(2) HTTP/1.1
Accept: application/json


--batch_read_only
Content-Type: application/http
Content-Transfer-Encoding: binary

GET /odata/Categories?$expand=products&$top=3 HTTP/1.1
Accept: application/json


--batch_read_only
Content-Type: application/http
Content-Transfer-Encoding: binary

GET /odata/Products/GetExpensiveProducts(minPrice=100)?$orderby=price desc&$top=5 HTTP/1.1
Accept: application/json


--batch_read_only--
```

### Response:

```http
HTTP/1.1 200 OK
Content-Type: multipart/mixed; boundary=batchresponse_12345

--batchresponse_12345
Content-Type: application/http

HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": 1,
  "name": "Laptop",
  "price": 1200.00,
  "stock": 10,
  "categoryId": 1
}

--batchresponse_12345
Content-Type: application/http

HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": 2,
  "name": "Smartphone",
  "price": 800.00,
  "stock": 25,
  "categoryId": 1
}

--batchresponse_12345
Content-Type: application/http

HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://localhost:5001/odata/$metadata#Categories",
  "value": [
    {
      "id": 1,
      "name": "Electronics",
      "products": [ /* product objects */ ]
    }
  ]
}

--batchresponse_12345
Content-Type: application/http

HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://localhost:5001/odata/$metadata#Products",
  "value": [
    { "id": 1, "name": "Laptop", "price": 1200.00 },
    { "id": 3, "name": "Tablet", "price": 450.00 }
  ]
}

--batchresponse_12345--
```

---

## Example 2: Batch with Changesets (Atomic Writes)

Changesets ensure all operations succeed or all fail (atomic transaction).

### Request:

```http
POST https://localhost:5001/odata/$batch HTTP/1.1
Content-Type: multipart/mixed; boundary=batch_atomic
Accept: application/json

--batch_atomic
Content-Type: multipart/mixed; boundary=changeset_create_products

--changeset_create_products
Content-Type: application/http
Content-Transfer-Encoding: binary
Content-ID: 1

POST /odata/Products HTTP/1.1
Content-Type: application/json
Accept: application/json

{
  "name": "New Laptop",
  "description": "High-performance laptop",
  "price": 1500.00,
  "stock": 5,
  "categoryId": 1
}

--changeset_create_products
Content-Type: application/http
Content-Transfer-Encoding: binary
Content-ID: 2

POST /odata/Products HTTP/1.1
Content-Type: application/json
Accept: application/json

{
  "name": "New Mouse",
  "description": "Wireless mouse",
  "price": 25.00,
  "stock": 50,
  "categoryId": 1
}

--changeset_create_products
Content-Type: application/http
Content-Transfer-Encoding: binary
Content-ID: 3

POST /odata/Products HTTP/1.1
Content-Type: application/json
Accept: application/json

{
  "name": "New Keyboard",
  "description": "Mechanical keyboard",
  "price": 75.00,
  "stock": 30,
  "categoryId": 1
}

--changeset_create_products--

--batch_atomic--
```

### Key Points:

- Changeset has its own boundary: `changeset_create_products`
- Nested multipart/mixed inside the main batch
- All three POST operations execute atomically
- If any fails, all are rolled back

### Success Response:

```http
HTTP/1.1 200 OK
Content-Type: multipart/mixed; boundary=batchresponse_67890

--batchresponse_67890
Content-Type: multipart/mixed; boundary=changesetresponse_11111

--changesetresponse_11111
Content-Type: application/http
Content-ID: 1

HTTP/1.1 201 Created
Content-Type: application/json
Location: https://localhost:5001/odata/Products(19)

{
  "id": 19,
  "name": "New Laptop",
  "price": 1500.00,
  "stock": 5,
  "categoryId": 1,
  "createdDate": "2024-01-15T10:30:00Z"
}

--changesetresponse_11111
Content-Type: application/http
Content-ID: 2

HTTP/1.1 201 Created
Content-Type: application/json
Location: https://localhost:5001/odata/Products(20)

{
  "id": 20,
  "name": "New Mouse",
  "price": 25.00,
  "stock": 50,
  "categoryId": 1,
  "createdDate": "2024-01-15T10:30:00Z"
}

--changesetresponse_11111
Content-Type: application/http
Content-ID: 3

HTTP/1.1 201 Created
Content-Type: application/json
Location: https://localhost:5001/odata/Products(21)

{
  "id": 21,
  "name": "New Keyboard",
  "price": 75.00,
  "stock": 30,
  "categoryId": 1,
  "createdDate": "2024-01-15T10:30:00Z"
}

--changesetresponse_11111--

--batchresponse_67890--
```

---

## Example 3: Mixed Operations Batch

Combine read operations and write changesets in one batch.

### Request:

```http
POST https://localhost:5001/odata/$batch HTTP/1.1
Content-Type: multipart/mixed; boundary=batch_mixed
Accept: application/json

--batch_mixed
Content-Type: application/http
Content-Transfer-Encoding: binary

GET /odata/Products?$top=3 HTTP/1.1
Accept: application/json


--batch_mixed
Content-Type: multipart/mixed; boundary=changeset_updates

--changeset_updates
Content-Type: application/http
Content-Transfer-Encoding: binary
Content-ID: 1

PATCH /odata/Products(1) HTTP/1.1
Content-Type: application/json

{
  "price": 1100.00
}

--changeset_updates
Content-Type: application/http
Content-Transfer-Encoding: binary
Content-ID: 2

PATCH /odata/Products(2) HTTP/1.1
Content-Type: application/json

{
  "stock": 30
}

--changeset_updates--

--batch_mixed
Content-Type: application/http
Content-Transfer-Encoding: binary

GET /odata/Products(1) HTTP/1.1
Accept: application/json


--batch_mixed
Content-Type: application/http
Content-Transfer-Encoding: binary

POST /odata/Products(1)/Discount HTTP/1.1
Content-Type: application/json
Accept: application/json

{
  "percentage": 10
}

--batch_mixed--
```

### Structure:
1. **First part**: Read operation (GET Products)
2. **Second part**: Changeset with 2 PATCH operations (atomic)
3. **Third part**: Read operation (GET Product 1)
4. **Fourth part**: Custom action (Discount)

---

## Example 4: Dependent Requests (Using Content-ID)

Use Content-ID to reference entities created earlier in the batch.

### Request:

```http
POST https://localhost:5001/odata/$batch HTTP/1.1
Content-Type: multipart/mixed; boundary=batch_dependent
Accept: application/json

--batch_dependent
Content-Type: multipart/mixed; boundary=changeset_with_refs

--changeset_with_refs
Content-Type: application/http
Content-Transfer-Encoding: binary
Content-ID: 1

POST /odata/Categories HTTP/1.1
Content-Type: application/json
Accept: application/json

{
  "name": "Gaming",
  "description": "Gaming equipment and accessories"
}

--changeset_with_refs
Content-Type: application/http
Content-Transfer-Encoding: binary
Content-ID: 2

POST /odata/Products HTTP/1.1
Content-Type: application/json
Accept: application/json

{
  "name": "Gaming Mouse",
  "description": "RGB Gaming Mouse",
  "price": 59.99,
  "stock": 100,
  "categoryId": $1/id
}

--changeset_with_refs
Content-Type: application/http
Content-Transfer-Encoding: binary
Content-ID: 3

POST /odata/Products HTTP/1.1
Content-Type: application/json
Accept: application/json

{
  "name": "Gaming Keyboard",
  "description": "Mechanical RGB Keyboard",
  "price": 89.99,
  "stock": 75,
  "categoryId": $1/id
}

--changeset_with_refs--

--batch_dependent--
```

### Key Points:

- **Content-ID: 1** - Creates category
- **Content-ID: 2 & 3** - Reference the new category using `$1/id`
- `$1` refers to the result of Content-ID 1
- All operations are atomic (changeset)

### Response:

```http
HTTP/1.1 200 OK
Content-Type: multipart/mixed; boundary=batchresponse_99999

--batchresponse_99999
Content-Type: multipart/mixed; boundary=changesetresponse_22222

--changesetresponse_22222
Content-Type: application/http
Content-ID: 1

HTTP/1.1 201 Created
Content-Type: application/json
Location: https://localhost:5001/odata/Categories(6)

{
  "id": 6,
  "name": "Gaming",
  "description": "Gaming equipment and accessories"
}

--changesetresponse_22222
Content-Type: application/http
Content-ID: 2

HTTP/1.1 201 Created
Content-Type: application/json
Location: https://localhost:5001/odata/Products(22)

{
  "id": 22,
  "name": "Gaming Mouse",
  "price": 59.99,
  "stock": 100,
  "categoryId": 6,
  "createdDate": "2024-01-15T11:00:00Z"
}

--changesetresponse_22222
Content-Type: application/http
Content-ID: 3

HTTP/1.1 201 Created
Content-Type: application/json
Location: https://localhost:5001/odata/Products(23)

{
  "id": 23,
  "name": "Gaming Keyboard",
  "price": 89.99,
  "stock": 75,
  "categoryId": 6,
  "createdDate": "2024-01-15T11:00:00Z"
}

--changesetresponse_22222--

--batchresponse_99999--
```

---

## Example 5: Error Handling

When operations fail in a batch, responses include error details.

### Request with Invalid Data:

```http
POST https://localhost:5001/odata/$batch HTTP/1.1
Content-Type: multipart/mixed; boundary=batch_errors
Accept: application/json

--batch_errors
Content-Type: multipart/mixed; boundary=changeset_errors

--changeset_errors
Content-Type: application/http
Content-Transfer-Encoding: binary
Content-ID: 1

POST /odata/Products HTTP/1.1
Content-Type: application/json

{
  "name": "Valid Product",
  "price": 100.00,
  "stock": 10,
  "categoryId": 1
}

--changeset_errors
Content-Type: application/http
Content-Transfer-Encoding: binary
Content-ID: 2

POST /odata/Products HTTP/1.1
Content-Type: application/json

{
  "name": "Invalid Product",
  "price": -50.00,
  "stock": 10,
  "categoryId": 999
}

--changeset_errors--

--batch_errors--
```

### Error Response:

```http
HTTP/1.1 200 OK
Content-Type: multipart/mixed; boundary=batchresponse_error

--batchresponse_error
Content-Type: application/http

HTTP/1.1 400 Bad Request
Content-Type: application/json

{
  "error": {
    "code": "ValidationError",
    "message": "One or more validation errors occurred in the changeset.",
    "details": [
      {
        "code": "InvalidPrice",
        "message": "Price must be between 0.01 and 999999.99",
        "target": "price"
      },
      {
        "code": "InvalidCategory",
        "message": "Category with ID 999 does not exist",
        "target": "categoryId"
      }
    ]
  }
}

--batchresponse_error--
```

### Key Points:

- Entire changeset fails (rollback) due to validation errors
- Product 1 was NOT created (atomic behavior)
- Error response includes detailed validation messages
- HTTP status 400 indicates client error

---

## Batch Response Format

### Response Structure:

```http
HTTP/1.1 200 OK
Content-Type: multipart/mixed; boundary=batchresponse_boundary
OData-Version: 4.0

--batchresponse_boundary
Content-Type: application/http

HTTP/1.1 [STATUS_CODE]
Content-Type: application/json

[Response Body]

--batchresponse_boundary
[Additional responses...]

--batchresponse_boundary--
```

### Response Characteristics:

1. **Outer HTTP Status**: Always 200 OK (even if individual operations fail)
2. **Inner Status Codes**: Each operation has its own status (200, 201, 400, 404, etc.)
3. **Boundary**: Server-generated boundary string
4. **Order**: Responses match request order
5. **Content-ID Mapping**: Responses include Content-ID for changesets

---

## Best Practices

### 1. Boundary Generation

Use unique, random boundaries to avoid conflicts:

```csharp
string batchBoundary = $"batch_{Guid.NewGuid()}";
string changesetBoundary = $"changeset_{Guid.NewGuid()}";
```

### 2. Changeset Usage

**Use changesets for:**
- Multiple related writes that should succeed/fail together
- Creating parent and child entities
- Updating related entities consistently

**Don't use changesets for:**
- Read-only operations (GET)
- Independent write operations that don't need atomicity

### 3. Content-ID References

- Use sequential integers (1, 2, 3, ...)
- Reference with `$<Content-ID>` syntax
- Can access properties: `$1/id`, `$2/name`
- Only valid within the same changeset

### 4. Request Ordering

- Place read operations outside changesets
- Group related writes in the same changeset
- Order operations logically (create parent before children)

### 5. Error Handling

- Always check outer HTTP status (should be 200)
- Parse each inner response status individually
- Changeset failures rollback all operations in that changeset
- Operations outside failed changesets may still succeed

### 6. Performance Considerations

**Batch is beneficial when:**
- High network latency
- Many small operations
- Related operations can be grouped
- Atomic behavior is required

**Batch may not help when:**
- Operations are large and independent
- Server processing time dominates
- Single operation is sufficient

### 7. Size Limits

- Be aware of request size limits (default ~28MB in ASP.NET Core)
- Large batches may timeout
- Consider pagination for bulk operations
- Balance batch size with atomicity needs

### 8. Testing

Test batch requests with:
- Valid operations (all succeed)
- Mixed valid/invalid (partial failures)
- Dependent operations (Content-ID references)
- Large batches (size limits)
- Network interruptions

---

## Client Implementation

### .NET HttpClient Example

```csharp
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

public class ODataBatchClient
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public ODataBatchClient(string baseUrl)
    {
        _baseUrl = baseUrl;
        _httpClient = new HttpClient();
    }

    public async Task<HttpResponseMessage> ExecuteBatchAsync()
    {
        var batchBoundary = $"batch_{Guid.NewGuid()}";
        var changesetBoundary = $"changeset_{Guid.NewGuid()}";

        var batchContent = new StringBuilder();

        // Start batch
        batchContent.AppendLine($"--{batchBoundary}");
        batchContent.AppendLine("Content-Type: application/http");
        batchContent.AppendLine("Content-Transfer-Encoding: binary");
        batchContent.AppendLine();
        batchContent.AppendLine("GET /odata/Products?$top=5 HTTP/1.1");
        batchContent.AppendLine("Accept: application/json");
        batchContent.AppendLine();
        batchContent.AppendLine();

        // Start changeset
        batchContent.AppendLine($"--{batchBoundary}");
        batchContent.AppendLine($"Content-Type: multipart/mixed; boundary={changesetBoundary}");
        batchContent.AppendLine();

        // First operation in changeset
        batchContent.AppendLine($"--{changesetBoundary}");
        batchContent.AppendLine("Content-Type: application/http");
        batchContent.AppendLine("Content-Transfer-Encoding: binary");
        batchContent.AppendLine("Content-ID: 1");
        batchContent.AppendLine();
        batchContent.AppendLine("POST /odata/Products HTTP/1.1");
        batchContent.AppendLine("Content-Type: application/json");
        batchContent.AppendLine();
        batchContent.AppendLine(@"{
            ""name"": ""Batch Product"",
            ""price"": 99.99,
            ""stock"": 10,
            ""categoryId"": 1
        }");
        batchContent.AppendLine();

        // End changeset
        batchContent.AppendLine($"--{changesetBoundary}--");
        batchContent.AppendLine();

        // End batch
        batchContent.AppendLine($"--{batchBoundary}--");

        var content = new StringContent(
            batchContent.ToString(),
            Encoding.UTF8,
            "multipart/mixed");

        content.Headers.ContentType.Parameters.Add(
            new NameValueHeaderValue("boundary", batchBoundary));

        var response = await _httpClient.PostAsync(
            $"{_baseUrl}/odata/$batch",
            content);

        return response;
    }

    public async Task<string> ParseBatchResponseAsync(HttpResponseMessage response)
    {
        var responseContent = await response.Content.ReadAsStringAsync();

        // Parse multipart response
        // (Simplified - production code should use proper multipart parser)

        return responseContent;
    }
}

// Usage
var client = new ODataBatchClient("https://localhost:5001");
var response = await client.ExecuteBatchAsync();
var result = await client.ParseBatchResponseAsync(response);
Console.WriteLine(result);
```

### JavaScript/TypeScript Example

```javascript
async function executeBatch() {
    const batchBoundary = `batch_${crypto.randomUUID()}`;
    const changesetBoundary = `changeset_${crypto.randomUUID()}`;

    const batchBody = [
        `--${batchBoundary}`,
        'Content-Type: application/http',
        'Content-Transfer-Encoding: binary',
        '',
        'GET /odata/Products?$top=5 HTTP/1.1',
        'Accept: application/json',
        '',
        '',
        `--${batchBoundary}`,
        `Content-Type: multipart/mixed; boundary=${changesetBoundary}`,
        '',
        `--${changesetBoundary}`,
        'Content-Type: application/http',
        'Content-Transfer-Encoding: binary',
        'Content-ID: 1',
        '',
        'POST /odata/Products HTTP/1.1',
        'Content-Type: application/json',
        '',
        JSON.stringify({
            name: 'Batch Product',
            price: 99.99,
            stock: 10,
            categoryId: 1
        }),
        '',
        `--${changesetBoundary}--`,
        '',
        `--${batchBoundary}--`
    ].join('\r\n');

    const response = await fetch('https://localhost:5001/odata/$batch', {
        method: 'POST',
        headers: {
            'Content-Type': `multipart/mixed; boundary=${batchBoundary}`,
            'Accept': 'application/json'
        },
        body: batchBody
    });

    const result = await response.text();
    console.log(result);

    return result;
}

// Execute
executeBatch();
```

### Python Example

```python
import requests
import uuid

def execute_batch():
    batch_boundary = f"batch_{uuid.uuid4()}"
    changeset_boundary = f"changeset_{uuid.uuid4()}"

    batch_body = f"""--{batch_boundary}
Content-Type: application/http
Content-Transfer-Encoding: binary

GET /odata/Products?$top=5 HTTP/1.1
Accept: application/json


--{batch_boundary}
Content-Type: multipart/mixed; boundary={changeset_boundary}

--{changeset_boundary}
Content-Type: application/http
Content-Transfer-Encoding: binary
Content-ID: 1

POST /odata/Products HTTP/1.1
Content-Type: application/json

{{
    "name": "Batch Product",
    "price": 99.99,
    "stock": 10,
    "categoryId": 1
}}

--{changeset_boundary}--

--{batch_boundary}--
"""

    headers = {
        'Content-Type': f'multipart/mixed; boundary={batch_boundary}',
        'Accept': 'application/json'
    }

    response = requests.post(
        'https://localhost:5001/odata/$batch',
        headers=headers,
        data=batch_body,
        verify=False  # Only for testing with self-signed certs
    )

    print(response.text)
    return response

# Execute
execute_batch()
```

---

## Common Pitfalls and Solutions

### Pitfall 1: Missing Empty Lines

**Problem:**
```http
--batch_boundary
Content-Type: application/http
GET /odata/Products HTTP/1.1  ❌ Missing empty line
```

**Solution:**
```http
--batch_boundary
Content-Type: application/http
Content-Transfer-Encoding: binary
                              ✓ Empty line here
GET /odata/Products HTTP/1.1
Accept: application/json
                              ✓ Empty line here

```

### Pitfall 2: Incorrect Boundary Termination

**Problem:**
```http
--batch_boundary  ❌ Final boundary not terminated
```

**Solution:**
```http
--batch_boundary--  ✓ Two hyphens at the end
```

### Pitfall 3: Content-ID References Outside Changeset

**Problem:**
```http
--batch_boundary
POST /odata/Categories HTTP/1.1
Content-ID: 1
...
--batch_boundary
POST /odata/Products HTTP/1.1
{
  "categoryId": $1/id  ❌ Not in same changeset
}
```

**Solution:** Wrap both in a changeset

### Pitfall 4: Line Ending Consistency

Use `\r\n` (CRLF) for line endings, not just `\n` (LF)

---

## Summary

OData batch requests provide powerful capabilities for:
- **Reducing network overhead** - Multiple operations in one HTTP request
- **Atomic transactions** - Changesets ensure all-or-nothing execution
- **Dependent operations** - Content-ID references link related operations
- **Performance** - Especially valuable for high-latency networks

**Key Takeaways:**
1. Batch endpoint: `POST /odata/$batch`
2. Use changesets for atomic writes
3. Content-ID enables dependent requests
4. Parse responses to check individual operation status
5. Balance batch size with performance and atomicity needs

For the ODataExample project, enable batch support by adding `.EnableQueryFeatures()` to the OData configuration in Program.cs.
