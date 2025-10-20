using System.ComponentModel.DataAnnotations;

namespace ODataExample.DTOs;

/// <summary>
/// DTO for updating an existing product
/// </summary>
public class UpdateProductDto
{
    /// <summary>
    /// Name of the product
    /// </summary>
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Product name must be between 3 and 200 characters")]
    public string? Name { get; set; }

    /// <summary>
    /// Description of the product
    /// </summary>
    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string? Description { get; set; }

    /// <summary>
    /// Price of the product
    /// </summary>
    [Range(0.01, 999999.99, ErrorMessage = "Price must be between 0.01 and 999999.99")]
    public decimal? Price { get; set; }

    /// <summary>
    /// Available stock quantity
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "Stock must be a non-negative number")]
    public int? Stock { get; set; }

    /// <summary>
    /// Category ID for the product
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Category ID must be a positive number")]
    public int? CategoryId { get; set; }
}
