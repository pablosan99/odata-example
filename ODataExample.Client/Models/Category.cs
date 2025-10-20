namespace ODataExample.Client.Models;

/// <summary>
/// Category model for OData client
/// </summary>
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<Product> Products { get; set; } = new();
}
