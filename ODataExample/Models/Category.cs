namespace ODataExample.Models;

/// <summary>
/// Represents a product category in the system
/// </summary>
public class Category
{
    /// <summary>
    /// Unique identifier for the category
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Name of the category
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Description of the category
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Collection of products in this category
    /// </summary>
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
