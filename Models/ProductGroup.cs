namespace Sabel.Api.Models;

public sealed class ProductGroup
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public List<Product> Products { get; set; } = [];
}
