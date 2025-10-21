using System.Text.Json.Serialization;

namespace ODataExample.Models;

/// <summary>
/// Represents a product category in the system
/// </summary>
public class Category
{
    /// <summary>
    /// Unique identifier for the category
    /// </summary>
    [JsonPropertyName("id")]
    public int Id { get; set; }

    /// <summary>
    /// Name of the category
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Description of the category
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Collection of products in this category
    /// </summary>
    [JsonPropertyName("products")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
