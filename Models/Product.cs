namespace Sabel.Api.Models;

public sealed class Product
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string GroupId { get; set; } = string.Empty;
    public ProductGroup? Group { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? Badge { get; set; }
    public string Unit { get; set; } = "kg";
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
