using System;

public sealed class ProductDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public int Price { get; set; }
    public int Quantity { get; set; }
    public string Content { get; set; }
    public string ImageUrl { get; set; }
    public List<string> Categories { get; set; }
}
