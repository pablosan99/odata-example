namespace ODataExample.Models;

/// <summary>
/// Represents a product in the system
/// </summary>
public class Product
{
    /// <summary>
    /// Unique identifier for the product
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Name of the product
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Description of the product
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Price of the product
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Available stock quantity
    /// </summary>
    public int Stock { get; set; }

    /// <summary>
    /// Date when the product was added to the system
    /// </summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Foreign key to the category
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Navigation property to the category
    /// </summary>
    public virtual Category? Category { get; set; }
}
