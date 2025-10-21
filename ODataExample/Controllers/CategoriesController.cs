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
/// OData controller for managing categories
/// </summary>
[Route("odata/categories")]
public class CategoriesController : ODataController
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CategoriesController> _logger;

    public CategoriesController(ApplicationDbContext context, ILogger<CategoriesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get all categories with OData query support
    /// </summary>
    /// <returns>List of categories</returns>
    [HttpGet]
    [EnableQuery(PageSize = 20)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        _logger.LogInformation("Getting all categories");
        return Ok(_context.Categories.Include(c => c.Products));
    }

    /// <summary>
    /// Get a single category by ID
    /// </summary>
    /// <param name="key">Category ID</param>
    /// <returns>Category details</returns>
    [HttpGet("{key}")]
    [EnableQuery]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute] int key)
    {
        _logger.LogInformation("Getting category with ID: {CategoryId}", key);

        var category = await _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == key);

        if (category == null)
        {
            _logger.LogWarning("Category with ID {CategoryId} not found", key);
            return NotFound();
        }

        return Ok(category);
    }

    /// <summary>
    /// Get products for a specific category
    /// </summary>
    /// <param name="key">Category ID</param>
    /// <returns>List of products in the category</returns>
    [HttpGet("{key}/Products")]
    [EnableQuery]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProducts([FromRoute] int key)
    {
        _logger.LogInformation("Getting products for category with ID: {CategoryId}", key);

        var category = await _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == key);

        if (category == null)
        {
            _logger.LogWarning("Category with ID {CategoryId} not found", key);
            return NotFound();
        }

        return Ok(category.Products);
    }

    /// <summary>
    /// Create a new category
    /// </summary>
    /// <param name="dto">Category creation data</param>
    /// <returns>Created category</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Post([FromBody] CreateCategoryDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var category = new Category
        {
            Name = dto.Name,
            Description = dto.Description
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created category with ID: {CategoryId}", category.Id);

        return Created(category);
    }

    /// <summary>
    /// Update an existing category (full update)
    /// </summary>
    /// <param name="key">Category ID</param>
    /// <param name="dto">Updated category data</param>
    /// <returns>No content on success</returns>
    [HttpPut("{key}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Put([FromRoute] int key, [FromBody] CreateCategoryDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var category = await _context.Categories.FindAsync(key);
        if (category == null)
        {
            return NotFound();
        }

        category.Name = dto.Name;
        category.Description = dto.Description;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated category with ID: {CategoryId}", key);

        return NoContent();
    }

    /// <summary>
    /// Partially update an existing category (PATCH)
    /// </summary>
    /// <param name="key">Category ID</param>
    /// <param name="delta">Delta changes</param>
    /// <returns>Updated category</returns>
    [HttpPatch("{key}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Patch([FromRoute] int key, [FromBody] Delta<Category> delta)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var category = await _context.Categories.FindAsync(key);
        if (category == null)
        {
            return NotFound();
        }

        delta.Patch(category);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Patched category with ID: {CategoryId}", key);

        return Updated(category);
    }

    /// <summary>
    /// Delete a category
    /// </summary>
    /// <param name="key">Category ID</param>
    /// <returns>No content on success</returns>
    [HttpDelete("{key}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Delete([FromRoute] int key)
    {
        var category = await _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == key);

        if (category == null)
        {
            return NotFound();
        }

        // Check if category has products
        if (category.Products.Any())
        {
            return BadRequest("Cannot delete category with existing products. Please reassign or delete products first.");
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted category with ID: {CategoryId}", key);

        return NoContent();
    }

    // ==================== CUSTOM ODATA FUNCTIONS ====================

    /// <summary>
    /// Get the count of products in a specific category
    /// </summary>
    /// <param name="key">Category ID</param>
    /// <returns>Number of products</returns>
    [HttpGet("{key}/GetProductCount()")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProductCount([FromRoute] int key)
    {
        var category = await _context.Categories.FindAsync(key);
        if (category == null)
        {
            return NotFound();
        }

        var count = await _context.Products.CountAsync(p => p.CategoryId == key);

        _logger.LogInformation("Category {CategoryId} has {Count} products", key, count);

        return Ok(count);
    }
}
