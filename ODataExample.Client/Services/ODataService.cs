using Simple.OData.Client;
using ODataExample.Client.Models;
using System.Reflection;

namespace ODataExample.Client.Services;

/// <summary>
/// Service for interacting with the OData API
/// </summary>
public class ODataService
{
    private readonly ODataClient _client;
    private readonly string _baseUrl;

    public ODataService(string baseUrl = "https://localhost:5234/odata")
    {
        _baseUrl = baseUrl;

        // Force load the V4 adapter assembly to ensure it's available
        try
        {
            var adapterPath = Path.Combine(AppContext.BaseDirectory, "Simple.OData.Client.V4.Adapter.dll");
            if (File.Exists(adapterPath))
            {
                Assembly.LoadFrom(adapterPath);
                Console.WriteLine("[OData] V4 Adapter loaded successfully");
            }
            else
            {
                Console.WriteLine($"[OData] Warning: V4 Adapter not found at {adapterPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[OData] Warning: Could not load V4 Adapter: {ex.Message}");
        }

        // Configure HttpClient to handle SSL certificate validation
        var httpClient = new HttpClient(new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
        })
        {
            BaseAddress = new Uri(_baseUrl)
        };

        // Configure OData client settings with relative URI
        var settings = new ODataClientSettings(httpClient, new Uri(string.Empty, UriKind.Relative))
        {
            IgnoreResourceNotFoundException = true,
            IgnoreUnmappedProperties = true,
            OnTrace = (message, args) => Console.WriteLine($"[OData Trace] {string.Format(message, args)}")
        };

        _client = new ODataClient(settings);
    }

    #region Query Operations

    /// <summary>
    /// Get all products
    /// </summary>
    public async Task<IEnumerable<Product>> GetAllProductsAsync()
    {
        Console.WriteLine("Fetching all products...");
        return await _client
            .For<Product>("Products")
            .FindEntriesAsync();
    }

    /// <summary>
    /// Get a single product by ID
    /// </summary>
    public async Task<Product?> GetProductByIdAsync(int id)
    {
        Console.WriteLine($"Fetching product with ID {id}...");
        try
        {
            return await _client
                .For<Product>("Products")
                .Key(id)
                .FindEntryAsync();
        }
        catch (WebRequestException ex) when (ex.Code == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    /// <summary>
    /// Get products with filtering
    /// </summary>
    public async Task<IEnumerable<Product>> GetProductsFilteredAsync(decimal minPrice)
    {
        Console.WriteLine($"Fetching products with price > {minPrice}...");
        return await _client
            .For<Product>("Products")
            .Filter(p => p.Price > minPrice)
            .FindEntriesAsync();
    }

    /// <summary>
    /// Get products with sorting
    /// </summary>
    public async Task<IEnumerable<Product>> GetProductsSortedByPriceAsync(bool descending = false)
    {
        Console.WriteLine($"Fetching products sorted by price ({(descending ? "descending" : "ascending")})...");
        var query = _client
            .For<Product>("Products");

        if (descending)
            query = query.OrderByDescending(p => p.Price);
        else
            query = query.OrderBy(p => p.Price);

        return await query.FindEntriesAsync();
    }

    /// <summary>
    /// Get products with pagination
    /// </summary>
    public async Task<IEnumerable<Product>> GetProductsWithPaginationAsync(int skip, int top)
    {
        Console.WriteLine($"Fetching products with skip={skip}, top={top}...");
        return await _client
            .For<Product>("Products")
            .Skip(skip)
            .Top(top)
            .FindEntriesAsync();
    }

    /// <summary>
    /// Get products with expand (include category)
    /// </summary>
    public async Task<IEnumerable<Product>> GetProductsWithCategoryAsync()
    {
        Console.WriteLine("Fetching products with expanded category...");
        return await _client
            .For<Product>("Products")
            .Expand(p => p.Category)
            .FindEntriesAsync();
    }

    /// <summary>
    /// Get products with select (specific fields only)
    /// </summary>
    public async Task<IEnumerable<Product>> GetProductsWithSelectAsync()
    {
        Console.WriteLine("Fetching products with selected fields (Id, Name, Price)...");
        return await _client
            .For<Product>("Products")
            .Select(p => new { p.Id, p.Name, p.Price })
            .FindEntriesAsync();
    }

    /// <summary>
    /// Search products by name
    /// </summary>
    public async Task<IEnumerable<Product>> SearchProductsByNameAsync(string searchTerm)
    {
        Console.WriteLine($"Searching products with name containing '{searchTerm}'...");
        return await _client
            .For<Product>("Products")
            .Filter(p => p.Name.Contains(searchTerm))
            .FindEntriesAsync();
    }

    /// <summary>
    /// Get all categories
    /// </summary>
    public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
        Console.WriteLine("Fetching all categories...");
        return await _client
            .For<Category>("Categories")
            .FindEntriesAsync();
    }

    /// <summary>
    /// Get category with its products
    /// </summary>
    public async Task<Category?> GetCategoryWithProductsAsync(int categoryId)
    {
        Console.WriteLine($"Fetching category {categoryId} with products...");
        try
        {
            return await _client
                .For<Category>("Categories")
                .Key(categoryId)
                .Expand(c => c.Products)
                .FindEntryAsync();
        }
        catch (WebRequestException ex) when (ex.Code == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    #endregion

    #region CRUD Operations

    /// <summary>
    /// Create a new product
    /// </summary>
    public async Task<Product> CreateProductAsync(string name, string? description, decimal price, int stock, int categoryId)
    {
        Console.WriteLine($"Creating new product: {name}...");

        var newProduct = new
        {
            Name = name,
            Description = description,
            Price = price,
            Stock = stock,
            CategoryId = categoryId
        };

        var createdProduct = await _client
            .For<Product>("Products")
            .Set(newProduct)
            .InsertEntryAsync();

        Console.WriteLine($"Product created with ID: {createdProduct.Id}");
        return createdProduct;
    }

    /// <summary>
    /// Update a product (full update)
    /// </summary>
    public async Task<Product> UpdateProductAsync(int id, string name, string? description, decimal price, int stock, int categoryId)
    {
        Console.WriteLine($"Updating product {id}...");

        var updatedProduct = new
        {
            Name = name,
            Description = description,
            Price = price,
            Stock = stock,
            CategoryId = categoryId
        };

        var product = await _client
            .For<Product>("Products")
            .Key(id)
            .Set(updatedProduct)
            .UpdateEntryAsync();

        Console.WriteLine($"Product {id} updated successfully");
        return product;
    }

    /// <summary>
    /// Partially update a product (PATCH)
    /// </summary>
    public async Task<Product> PatchProductAsync(int id, Dictionary<string, object> updates)
    {
        Console.WriteLine($"Patching product {id}...");

        var product = await _client
            .For<Product>("Products")
            .Key(id)
            .Set(updates)
            .UpdateEntryAsync();

        Console.WriteLine($"Product {id} patched successfully");
        return product;
    }

    /// <summary>
    /// Delete a product
    /// </summary>
    public async Task DeleteProductAsync(int id)
    {
        Console.WriteLine($"Deleting product {id}...");

        await _client
            .For<Product>("Products")
            .Key(id)
            .DeleteEntryAsync();

        Console.WriteLine($"Product {id} deleted successfully");
    }

    /// <summary>
    /// Create a new category
    /// </summary>
    public async Task<Category> CreateCategoryAsync(string name, string? description)
    {
        Console.WriteLine($"Creating new category: {name}...");

        var newCategory = new
        {
            Name = name,
            Description = description
        };

        var createdCategory = await _client
            .For<Category>("Categories")
            .Set(newCategory)
            .InsertEntryAsync();

        Console.WriteLine($"Category created with ID: {createdCategory.Id}");
        return createdCategory;
    }

    #endregion

    #region Custom Actions and Functions

    /// <summary>
    /// Apply discount to a product (Custom Action)
    /// </summary>
    public async Task<decimal> ApplyDiscountAsync(int productId, decimal percentage)
    {
        Console.WriteLine($"Applying {percentage}% discount to product {productId}...");

        var result = await _client
            .For<Product>("Products")
            .Key(productId)
            .Action("Discount")
            .Set(new { percentage })
            .ExecuteAsScalarAsync<decimal>();

        Console.WriteLine($"Discount applied. New price: ${result:F2}");
        return result;
    }

    /// <summary>
    /// Bulk update stock for all products (Custom Action)
    /// </summary>
    public async Task<int> BulkUpdateStockAsync(int quantity)
    {
        Console.WriteLine($"Bulk updating stock by {quantity} units...");

        var result = await _client
            .For<Product>("Products")
            .Action("BulkUpdateStock")
            .Set(new { quantity })
            .ExecuteAsScalarAsync<int>();

        Console.WriteLine($"Stock updated for {result} products");
        return result;
    }

    /// <summary>
    /// Get expensive products (Custom Function)
    /// </summary>
    public async Task<IEnumerable<Product>> GetExpensiveProductsAsync(decimal minPrice)
    {
        Console.WriteLine($"Fetching expensive products (>= ${minPrice})...");

        var result = await _client
            .For<Product>("Products")
            .Function("GetExpensiveProducts")
            .Set(new { minPrice })
            .ExecuteAsEnumerableAsync();

        var products = result.ToList();

        Console.WriteLine($"Found {products.Count} expensive products");
        return products;
    }

    /// <summary>
    /// Get product count for a category (Custom Function)
    /// </summary>
    public async Task<int> GetCategoryProductCountAsync(int categoryId)
    {
        Console.WriteLine($"Getting product count for category {categoryId}...");

        var result = await _client
            .For<Category>("Categories")
            .Key(categoryId)
            .Function("GetProductCount")
            .ExecuteAsScalarAsync<int>();

        Console.WriteLine($"Category {categoryId} has {result} products");
        return result;
    }

    #endregion

    #region Batch Operations (Demo - Parallel Requests Alternative)

    /// <summary>
    /// Demonstrate parallel requests (alternative to batch)
    /// NOTE: Batch requests are not fully supported in ASP.NET Core OData 9.x
    /// This shows the equivalent using parallel async requests
    /// </summary>
    public async Task ExecuteParallelRequestsAsync()
    {
        Console.WriteLine("===========================================");
        Console.WriteLine("BATCH ALTERNATIVE: Parallel Requests Demo");
        Console.WriteLine("===========================================");
        Console.WriteLine();
        Console.WriteLine("NOTE: OData batch requests are not fully supported in ASP.NET Core OData 9.x.");
        Console.WriteLine("This demonstrates the equivalent using parallel async requests.");
        Console.WriteLine();
        Console.WriteLine("In a true batch request, these 3 operations would be sent in ONE HTTP request.");
        Console.WriteLine("Here we're simulating that with 3 parallel requests:");
        Console.WriteLine();

        var startTime = DateTime.Now;

        // Execute 3 requests in parallel (simulating batch behavior)
        var task1 = GetProductByIdAsync(1);
        var task2 = GetProductByIdAsync(2);
        var task3 = _client.For<Category>("Categories").Top(3).FindEntriesAsync();

        Console.WriteLine("Executing 3 requests in parallel...");
        await Task.WhenAll(task1, task2, task3);

        var elapsedTime = (DateTime.Now - startTime).TotalMilliseconds;

        Console.WriteLine();
        Console.WriteLine($"All 3 requests completed in {elapsedTime:F0}ms");
        Console.WriteLine();
        Console.WriteLine("Results:");
        Console.WriteLine("--------");

        if (task1.Result != null)
        {
            Console.WriteLine($"Product 1: {task1.Result.Name} - ${task1.Result.Price:F2}");
        }

        if (task2.Result != null)
        {
            Console.WriteLine($"Product 2: {task2.Result.Name} - ${task2.Result.Price:F2}");
        }

        var categories = task3.Result.ToList();
        Console.WriteLine($"Categories: Retrieved {categories.Count} categories");

        Console.WriteLine();
        Console.WriteLine("Benefits of True Batch Requests:");
        Console.WriteLine("- Single HTTP connection (reduces overhead)");
        Console.WriteLine("- Atomic operations with changesets (all-or-nothing)");
        Console.WriteLine("- Reduced network latency");
        Console.WriteLine("- Server can optimize execution");
        Console.WriteLine();
        Console.WriteLine("See BATCH_EXAMPLES.md for complete batch request documentation.");
    }

    /// <summary>
    /// Show batch request format example (educational)
    /// </summary>
    public void ShowBatchRequestFormat()
    {
        Console.WriteLine("===========================================");
        Console.WriteLine("BATCH REQUEST FORMAT EXAMPLE");
        Console.WriteLine("===========================================");
        Console.WriteLine();
        Console.WriteLine("OData Batch Request Structure (multipart/mixed format):");
        Console.WriteLine();

        var batchBoundary = "batch_36522ad7";
        Console.WriteLine("POST /odata/$batch HTTP/1.1");
        Console.WriteLine($"Content-Type: multipart/mixed; boundary={batchBoundary}");
        Console.WriteLine();
        Console.WriteLine($"--{batchBoundary}");
        Console.WriteLine("Content-Type: application/http");
        Console.WriteLine("Content-Transfer-Encoding: binary");
        Console.WriteLine();
        Console.WriteLine("GET /odata/Products(1) HTTP/1.1");
        Console.WriteLine("Accept: application/json");
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine($"--{batchBoundary}");
        Console.WriteLine("Content-Type: application/http");
        Console.WriteLine("Content-Transfer-Encoding: binary");
        Console.WriteLine();
        Console.WriteLine("GET /odata/Products(2) HTTP/1.1");
        Console.WriteLine("Accept: application/json");
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine($"--{batchBoundary}--");
        Console.WriteLine();
        Console.WriteLine("Key Points:");
        Console.WriteLine("- Boundary separates individual requests");
        Console.WriteLine("- Each request has its own HTTP method and headers");
        Console.WriteLine("- Final boundary ends with double hyphens (--)");
        Console.WriteLine("- Changesets use nested multipart/mixed for atomic operations");
        Console.WriteLine();
        Console.WriteLine("See BATCH_EXAMPLES.md for complete documentation with 5 detailed examples.");
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Test connection to the OData service
    /// </summary>
    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            Console.WriteLine($"Testing connection to {_baseUrl}...");
            await _client.For<Product>("Products").Top(1).FindEntriesAsync();
            Console.WriteLine("Connection successful!");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Connection failed: {ex.Message}");
            return false;
        }
    }

    #endregion
}
