using FluentValidation;

public class CreateProductDtoValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required")
            .MinimumLength(3)
            .WithMessage("Title must be at least 3 characters")
            .MaximumLength(200)
            .WithMessage("Title must not exceed 200 characters");

        RuleFor(x => x.Content)
            .NotEmpty()
            .WithMessage("Content is required")
            .MinimumLength(10)
            .WithMessage("Content must be at least 10 characters");

        RuleFor(x => x.Price)
            .NotEmpty()
            .WithMessage("Price is required")
            .GreaterThan(0)
            .WithMessage("Price must be greater than 0")
            .LessThan(1000000)
            .WithMessage("Price must not exceed 1,000,000");

        RuleFor(x => x.Quantity)
            .NotEmpty()
            .WithMessage("Quantity is required")
            .GreaterThanOrEqualTo(0)
            .WithMessage("Quantity cannot be negative")
            .LessThan(100000)
            .WithMessage("Quantity must not exceed 100,000");

        // RuleFor(x => x.ImageUrl)
        //     .MaximumLength(500)
        //     .WithMessage("Image URL must not exceed 500 characters")
        //     .Matches(@"^(https?:\/\/.*\.(jpg|png|gif|jpeg|webp))?$")
        //     .When(x => !string.IsNullOrEmpty(x.ImageUrl))
        //     .WithMessage("Invalid image URL format (must be jpg, png, gif, jpeg, webp)");

        RuleFor(x => x.CategoryIds)
            .NotEmpty()
            .WithMessage("At least one category is required")
            .Must(x => x.Count <= 10)
            .WithMessage("Maximum 10 categories allowed")
            .ForEach(categoryId =>
            {
                categoryId.GreaterThan(0).WithMessage("Category ID must be greater than 0");
            });
    }
}
