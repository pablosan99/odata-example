using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Deltas;
using Microsoft.AspNetCore.OData.Formatter;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;
using ODataExample.Data;
using ODataExample.DTOs;
using ODataExample.Models;

namespace ODataExample.Controllers;

/// <summary>
/// OData controller for managing products
/// </summary>
[Route("odata/products")]
public class ProductsController : ODataController
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(ApplicationDbContext context, ILogger<ProductsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get all products with OData query support
    /// </summary>
    /// <returns>List of products</returns>
    [HttpGet]
    [EnableQuery(PageSize = 20)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        _logger.LogInformation("Getting all products");
        return Ok(_context.Products.Include(p => p.Category));
    }

    /// <summary>
    /// Get a single product by ID
    /// </summary>
    /// <param name="key">Product ID</param>
    /// <returns>Product details</returns>
    [HttpGet("{key}")]
    [EnableQuery]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute] int key)
    {
        _logger.LogInformation("Getting product with ID: {ProductId}", key);

        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == key);

        if (product == null)
        {
            _logger.LogWarning("Product with ID {ProductId} not found", key);
            return NotFound();
        }

        return Ok(product);
    }

    /// <summary>
    /// Create a new product
    /// </summary>
    /// <param name="dto">Product creation data</param>
    /// <returns>Created product</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Post([FromBody] CreateProductDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Check if category exists
        var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);
        if (!categoryExists)
        {
            return BadRequest($"Category with ID {dto.CategoryId} does not exist");
        }

        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock,
            CategoryId = dto.CategoryId,
            CreatedDate = DateTime.UtcNow
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created product with ID: {ProductId}", product.Id);

        return Created(product);
    }

    /// <summary>
    /// Update an existing product (full update)
    /// </summary>
    /// <param name="key">Product ID</param>
    /// <param name="dto">Updated product data</param>
    /// <returns>No content on success</returns>
    [HttpPut("{key}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Put([FromRoute] int key, [FromBody] CreateProductDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var product = await _context.Products.FindAsync(key);
        if (product == null)
        {
            return NotFound();
        }

        // Check if category exists
        var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);
        if (!categoryExists)
        {
            return BadRequest($"Category with ID {dto.CategoryId} does not exist");
        }

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.Stock = dto.Stock;
        product.CategoryId = dto.CategoryId;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated product with ID: {ProductId}", key);

        return NoContent();
    }

    /// <summary>
    /// Partially update an existing product (PATCH)
    /// </summary>
    /// <param name="key">Product ID</param>
    /// <param name="delta">Delta changes</param>
    /// <returns>Updated product</returns>
    [HttpPatch("{key}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Patch([FromRoute] int key, [FromBody] Delta<Product> delta)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var product = await _context.Products.FindAsync(key);
        if (product == null)
        {
            return NotFound();
        }

        delta.Patch(product);

        // Validate category if it was changed
        if (delta.GetChangedPropertyNames().Contains("CategoryId"))
        {
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == product.CategoryId);
            if (!categoryExists)
            {
                return BadRequest($"Category with ID {product.CategoryId} does not exist");
            }
        }

        await _context.SaveChangesAsync();

        _logger.LogInformation("Patched product with ID: {ProductId}", key);

        return Updated(product);
    }

    /// <summary>
    /// Delete a product
    /// </summary>
    /// <param name="key">Product ID</param>
    /// <returns>No content on success</returns>
    [HttpDelete("{key}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] int key)
    {
        var product = await _context.Products.FindAsync(key);
        if (product == null)
        {
            return NotFound();
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted product with ID: {ProductId}", key);

        return NoContent();
    }

    // ==================== CUSTOM ODATA ACTIONS ====================

    /// <summary>
    /// Apply a discount to a specific product
    /// </summary>
    /// <param name="key">Product ID</param>
    /// <param name="percentage">Discount percentage (0-100)</param>
    /// <returns>New discounted price</returns>
    [HttpPost("{key}/Discount")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Discount([FromRoute] int key, [FromBody] ODataActionParameters parameters)
    {
        if (!parameters.TryGetValue("percentage", out var percentageObj) || percentageObj is not decimal percentage)
        {
            return BadRequest("Invalid or missing 'percentage' parameter");
        }

        if (percentage < 0 || percentage > 100)
        {
            return BadRequest("Percentage must be between 0 and 100");
        }

        var product = await _context.Products.FindAsync(key);
        if (product == null)
        {
            return NotFound();
        }

        var discountAmount = product.Price * (percentage / 100);
        product.Price -= discountAmount;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Applied {Percentage}% discount to product {ProductId}. New price: {Price}",
            percentage, key, product.Price);

        return Ok(product.Price);
    }

    /// <summary>
    /// Bulk update stock for all products
    /// </summary>
    /// <param name="parameters">Action parameters containing quantity adjustment</param>
    /// <returns>Number of products updated</returns>
    [HttpPost("BulkUpdateStock")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> BulkUpdateStock([FromBody] ODataActionParameters parameters)
    {
        if (!parameters.TryGetValue("quantity", out var quantityObj) || quantityObj is not int quantity)
        {
            return BadRequest("Invalid or missing 'quantity' parameter");
        }

        var products = await _context.Products.ToListAsync();

        foreach (var product in products)
        {
            product.Stock += quantity;
            // Ensure stock doesn't go below 0
            if (product.Stock < 0)
            {
                product.Stock = 0;
            }
        }

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Bulk updated stock for {Count} products by {Quantity}",
            products.Count, quantity);

        return Ok(products.Count);
    }

    // ==================== CUSTOM ODATA FUNCTIONS ====================

    /// <summary>
    /// Get all products with price greater than or equal to specified minimum
    /// </summary>
    /// <param name="minPrice">Minimum price filter</param>
    /// <returns>Filtered products</returns>
    [HttpGet("GetExpensiveProducts(minPrice={minPrice})")]
    [EnableQuery]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetExpensiveProducts([FromRoute] decimal minPrice)
    {
        _logger.LogInformation("Getting products with price >= {MinPrice}", minPrice);

        var products = _context.Products
            .Include(p => p.Category)
            .Where(p => p.Price >= minPrice);

        return Ok(products);
    }
}
