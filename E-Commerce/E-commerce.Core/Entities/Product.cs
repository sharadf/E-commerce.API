public sealed class Product
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public string? ImageUrl { get; set; }
    public int Price { get; set; }
    public int Quantity { get; set; }
    public List<ProductCategory> ProductCategories { get; set; } = new();
}
