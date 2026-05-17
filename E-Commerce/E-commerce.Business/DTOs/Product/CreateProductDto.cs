using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

public sealed class CreateProductDto
{
    [Required]
    public string Title { get; set; }

    [Required]
    public string Content { get; set; }

    [Required]
    public int Price { get; set; }

    [Required]
    public int Quantity { get; set; }

    public required IFormFile ImageUrl { get; set; }

    [Required]
    public List<int> CategoryIds { get; set; }
}
