using System.ComponentModel.DataAnnotations;

public sealed class CreateCategoryDto
{
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Name { get; set; }
}
