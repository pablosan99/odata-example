using ODataExample.Client.Services;
using ODataExample.Client.Models;

namespace ODataExample.Client;

class Program
{
    private static ODataService? _odataService;

    static async Task Main(string[] args)
    {
        Console.WriteLine("==============================================");
        Console.WriteLine("  OData Example API - Console Client");
        Console.WriteLine("==============================================");
        Console.WriteLine();

        string baseUrl = args.Length > 0 ? args[0] : "https://localhost:5234/odata";
        Console.WriteLine($"Connecting to: {baseUrl}");
        Console.WriteLine();

        _odataService = new ODataService(baseUrl);

        // Test connection
        var connected = await _odataService.TestConnectionAsync();
        if (!connected)
        {
            Console.WriteLine();
            Console.WriteLine("Failed to connect to the API. Please make sure:");
            Console.WriteLine("1. The OData API is running (dotnet run in ODataExample project)");
            Console.WriteLine("2. The URL is correct (default: https://localhost:5234/odata)");
            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            return;
        }

        Console.WriteLine();

        // Main menu loop
        while (true)
        {
            DisplayMenu();
            var choice = Console.ReadLine();

            try
            {
                await HandleMenuChoice(choice);
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: {ex.Message}");
                Console.ResetColor();
            }

            if (choice == "0") break;

            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }

    static void DisplayMenu()
    {
        Console.Clear();
        Console.WriteLine("==============================================");
        Console.WriteLine("  OData Example API - Console Client");
        Console.WriteLine("==============================================");
        Console.WriteLine();
        Console.WriteLine("QUERY OPERATIONS:");
        Console.WriteLine("  1.  Get all products");
        Console.WriteLine("  2.  Get product by ID");
        Console.WriteLine("  3.  Get products filtered by price");
        Console.WriteLine("  4.  Get products sorted by price");
        Console.WriteLine("  5.  Get products with pagination");
        Console.WriteLine("  6.  Get products with category (expand)");
        Console.WriteLine("  7.  Get products with select (specific fields)");
        Console.WriteLine("  8.  Search products by name");
        Console.WriteLine();
        Console.WriteLine("CATEGORY OPERATIONS:");
        Console.WriteLine("  9.  Get all categories");
        Console.WriteLine("  10. Get category with products");
        Console.WriteLine();
        Console.WriteLine("CRUD OPERATIONS:");
        Console.WriteLine("  11. Create a new product");
        Console.WriteLine("  12. Update a product (PUT)");
        Console.WriteLine("  13. Partially update a product (PATCH)");
        Console.WriteLine("  14. Delete a product");
        Console.WriteLine("  15. Create a new category");
        Console.WriteLine();
        Console.WriteLine("CUSTOM ACTIONS & FUNCTIONS:");
        Console.WriteLine("  16. Apply discount to product");
        Console.WriteLine("  17. Bulk update stock");
        Console.WriteLine("  18. Get expensive products");
        Console.WriteLine("  19. Get category product count");
        Console.WriteLine();
        Console.WriteLine("BATCH OPERATIONS (Educational Demo):");
        Console.WriteLine("  20. Parallel requests demo (batch alternative)");
        Console.WriteLine("  21. Show batch request format");
        Console.WriteLine();
        Console.WriteLine("  0.  Exit");
        Console.WriteLine("==============================================");
        Console.Write("Enter your choice: ");
    }

    static async Task HandleMenuChoice(string? choice)
    {
        Console.WriteLine();

        switch (choice)
        {
            case "1":
                await GetAllProducts();
                break;
            case "2":
                await GetProductById();
                break;
            case "3":
                await GetProductsFiltered();
                break;
            case "4":
                await GetProductsSorted();
                break;
            case "5":
                await GetProductsWithPagination();
                break;
            case "6":
                await GetProductsWithCategory();
                break;
            case "7":
                await GetProductsWithSelect();
                break;
            case "8":
                await SearchProductsByName();
                break;
            case "9":
                await GetAllCategories();
                break;
            case "10":
                await GetCategoryWithProducts();
                break;
            case "11":
                await CreateProduct();
                break;
            case "12":
                await UpdateProduct();
                break;
            case "13":
                await PatchProduct();
                break;
            case "14":
                await DeleteProduct();
                break;
            case "15":
                await CreateCategory();
                break;
            case "16":
                await ApplyDiscount();
                break;
            case "17":
                await BulkUpdateStock();
                break;
            case "18":
                await GetExpensiveProducts();
                break;
            case "19":
                await GetCategoryProductCount();
                break;
            case "20":
                await ExecuteParallelRequests();
                break;
            case "21":
                ShowBatchFormat();
                break;
            case "0":
                Console.WriteLine("Goodbye!");
                break;
            default:
                Console.WriteLine("Invalid choice. Please try again.");
                break;
        }
    }

    #region Query Operations

    static async Task GetAllProducts()
    {
        var products = await _odataService!.GetAllProductsAsync();
        DisplayProducts(products);
    }

    static async Task GetProductById()
    {
        Console.Write("Enter product ID: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var product = await _odataService!.GetProductByIdAsync(id);
            if (product != null)
            {
                DisplayProducts(new[] { product });
            }
            else
            {
                Console.WriteLine($"Product with ID {id} not found.");
            }
        }
        else
        {
            Console.WriteLine("Invalid ID.");
        }
    }

    static async Task GetProductsFiltered()
    {
        Console.Write("Enter minimum price: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal minPrice))
        {
            var products = await _odataService!.GetProductsFilteredAsync(minPrice);
            DisplayProducts(products);
        }
        else
        {
            Console.WriteLine("Invalid price.");
        }
    }

    static async Task GetProductsSorted()
    {
        Console.Write("Sort descending? (y/n): ");
        bool descending = Console.ReadLine()?.ToLower() == "y";
        var products = await _odataService!.GetProductsSortedByPriceAsync(descending);
        DisplayProducts(products);
    }

    static async Task GetProductsWithPagination()
    {
        Console.Write("Enter skip count: ");
        if (int.TryParse(Console.ReadLine(), out int skip))
        {
            Console.Write("Enter top count: ");
            if (int.TryParse(Console.ReadLine(), out int top))
            {
                var products = await _odataService!.GetProductsWithPaginationAsync(skip, top);
                DisplayProducts(products);
            }
            else
            {
                Console.WriteLine("Invalid top count.");
            }
        }
        else
        {
            Console.WriteLine("Invalid skip count.");
        }
    }

    static async Task GetProductsWithCategory()
    {
        var products = await _odataService!.GetProductsWithCategoryAsync();
        DisplayProducts(products, showCategory: true);
    }

    static async Task GetProductsWithSelect()
    {
        var products = await _odataService!.GetProductsWithSelectAsync();
        Console.WriteLine($"Retrieved {products.Count()} products (selected fields only):");
        Console.WriteLine();
        foreach (var product in products)
        {
            Console.WriteLine($"  ID: {product.Id}, Name: {product.Name}, Price: ${product.Price:F2}");
        }
    }

    static async Task SearchProductsByName()
    {
        Console.Write("Enter search term: ");
        string? searchTerm = Console.ReadLine();
        if (!string.IsNullOrEmpty(searchTerm))
        {
            var products = await _odataService!.SearchProductsByNameAsync(searchTerm);
            DisplayProducts(products);
        }
        else
        {
            Console.WriteLine("Invalid search term.");
        }
    }

    static async Task GetAllCategories()
    {
        var categories = await _odataService!.GetAllCategoriesAsync();
        DisplayCategories(categories);
    }

    static async Task GetCategoryWithProducts()
    {
        Console.Write("Enter category ID: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var category = await _odataService!.GetCategoryWithProductsAsync(id);
            if (category != null)
            {
                Console.WriteLine($"Category: {category.Name}");
                Console.WriteLine($"Description: {category.Description}");
                Console.WriteLine($"Products: {category.Products.Count}");
                Console.WriteLine();
                DisplayProducts(category.Products);
            }
            else
            {
                Console.WriteLine($"Category with ID {id} not found.");
            }
        }
        else
        {
            Console.WriteLine("Invalid ID.");
        }
    }

    #endregion

    #region CRUD Operations

    static async Task CreateProduct()
    {
        Console.Write("Product name: ");
        string? name = Console.ReadLine();

        Console.Write("Description: ");
        string? description = Console.ReadLine();

        Console.Write("Price: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal price))
        {
            Console.WriteLine("Invalid price.");
            return;
        }

        Console.Write("Stock: ");
        if (!int.TryParse(Console.ReadLine(), out int stock))
        {
            Console.WriteLine("Invalid stock.");
            return;
        }

        Console.Write("Category ID: ");
        if (!int.TryParse(Console.ReadLine(), out int categoryId))
        {
            Console.WriteLine("Invalid category ID.");
            return;
        }

        if (string.IsNullOrEmpty(name))
        {
            Console.WriteLine("Name is required.");
            return;
        }

        var product = await _odataService!.CreateProductAsync(name, description, price, stock, categoryId);
        Console.WriteLine();
        DisplayProducts(new[] { product });
    }

    static async Task UpdateProduct()
    {
        Console.Write("Product ID to update: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        Console.Write("New name: ");
        string? name = Console.ReadLine();

        Console.Write("New description: ");
        string? description = Console.ReadLine();

        Console.Write("New price: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal price))
        {
            Console.WriteLine("Invalid price.");
            return;
        }

        Console.Write("New stock: ");
        if (!int.TryParse(Console.ReadLine(), out int stock))
        {
            Console.WriteLine("Invalid stock.");
            return;
        }

        Console.Write("New category ID: ");
        if (!int.TryParse(Console.ReadLine(), out int categoryId))
        {
            Console.WriteLine("Invalid category ID.");
            return;
        }

        if (string.IsNullOrEmpty(name))
        {
            Console.WriteLine("Name is required.");
            return;
        }

        var product = await _odataService!.UpdateProductAsync(id, name, description, price, stock, categoryId);
        Console.WriteLine();
        DisplayProducts(new[] { product });
    }

    static async Task PatchProduct()
    {
        Console.Write("Product ID to patch: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        var updates = new Dictionary<string, object>();

        Console.Write("Update price? (y/n): ");
        if (Console.ReadLine()?.ToLower() == "y")
        {
            Console.Write("New price: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal price))
            {
                updates["Price"] = price;
            }
        }

        Console.Write("Update stock? (y/n): ");
        if (Console.ReadLine()?.ToLower() == "y")
        {
            Console.Write("New stock: ");
            if (int.TryParse(Console.ReadLine(), out int stock))
            {
                updates["Stock"] = stock;
            }
        }

        if (updates.Count == 0)
        {
            Console.WriteLine("No updates specified.");
            return;
        }

        var product = await _odataService!.PatchProductAsync(id, updates);
        Console.WriteLine();
        DisplayProducts(new[] { product });
    }

    static async Task DeleteProduct()
    {
        Console.Write("Product ID to delete: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        Console.Write($"Are you sure you want to delete product {id}? (y/n): ");
        if (Console.ReadLine()?.ToLower() == "y")
        {
            await _odataService!.DeleteProductAsync(id);
        }
        else
        {
            Console.WriteLine("Delete cancelled.");
        }
    }

    static async Task CreateCategory()
    {
        Console.Write("Category name: ");
        string? name = Console.ReadLine();

        Console.Write("Description: ");
        string? description = Console.ReadLine();

        if (string.IsNullOrEmpty(name))
        {
            Console.WriteLine("Name is required.");
            return;
        }

        var category = await _odataService!.CreateCategoryAsync(name, description);
        Console.WriteLine();
        DisplayCategories(new[] { category });
    }

    #endregion

    #region Custom Actions & Functions

    static async Task ApplyDiscount()
    {
        Console.Write("Product ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        Console.Write("Discount percentage (0-100): ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal percentage) || percentage < 0 || percentage > 100)
        {
            Console.WriteLine("Invalid percentage.");
            return;
        }

        await _odataService!.ApplyDiscountAsync(id, percentage);
    }

    static async Task BulkUpdateStock()
    {
        Console.Write("Quantity to add (negative to reduce): ");
        if (!int.TryParse(Console.ReadLine(), out int quantity))
        {
            Console.WriteLine("Invalid quantity.");
            return;
        }

        await _odataService!.BulkUpdateStockAsync(quantity);
    }

    static async Task GetExpensiveProducts()
    {
        Console.Write("Minimum price: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal minPrice))
        {
            Console.WriteLine("Invalid price.");
            return;
        }

        var products = await _odataService!.GetExpensiveProductsAsync(minPrice);
        DisplayProducts(products);
    }

    static async Task GetCategoryProductCount()
    {
        Console.Write("Category ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        await _odataService!.GetCategoryProductCountAsync(id);
    }

    #endregion

    #region Batch Operations (Educational Demo)

    static async Task ExecuteParallelRequests()
    {
        await _odataService!.ExecuteParallelRequestsAsync();
    }

    static void ShowBatchFormat()
    {
        _odataService!.ShowBatchRequestFormat();
    }

    #endregion

    #region Display Helpers

    static void DisplayProducts(IEnumerable<Product> products, bool showCategory = false)
    {
        var productList = products.ToList();
        Console.WriteLine($"Retrieved {productList.Count} product(s):");
        Console.WriteLine();

        if (!productList.Any())
        {
            Console.WriteLine("  No products found.");
            return;
        }

        foreach (var product in productList)
        {
            Console.WriteLine($"  ID: {product.Id}");
            Console.WriteLine($"  Name: {product.Name}");
            if (!string.IsNullOrEmpty(product.Description))
                Console.WriteLine($"  Description: {product.Description}");
            Console.WriteLine($"  Price: ${product.Price:F2}");
            Console.WriteLine($"  Stock: {product.Stock}");
            Console.WriteLine($"  Created: {product.CreatedDate:yyyy-MM-dd}");
            if (showCategory && product.Category != null)
            {
                Console.WriteLine($"  Category: {product.Category.Name}");
            }
            Console.WriteLine();
        }
    }

    static void DisplayCategories(IEnumerable<Category> categories)
    {
        var categoryList = categories.ToList();
        Console.WriteLine($"Retrieved {categoryList.Count} category(ies):");
        Console.WriteLine();

        if (!categoryList.Any())
        {
            Console.WriteLine("  No categories found.");
            return;
        }

        foreach (var category in categoryList)
        {
            Console.WriteLine($"  ID: {category.Id}");
            Console.WriteLine($"  Name: {category.Name}");
            if (!string.IsNullOrEmpty(category.Description))
                Console.WriteLine($"  Description: {category.Description}");
            Console.WriteLine($"  Products: {category.Products?.Count ?? 0}");
            Console.WriteLine();
        }
    }

    #endregion
}
