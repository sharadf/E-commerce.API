using System.Security.Claims;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepo;
    private readonly ICategoryRepository _categoryRepo;

    public ProductService(IProductRepository productRepo, ICategoryRepository categoryRepo)
    {
        _productRepo = productRepo;
        _categoryRepo = categoryRepo;
    }

    public async Task<List<ProductDto>> GetAllAsync()
    {
        var products = await _productRepo.GetAllAsync();

        return products
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Title = p.Title,
                Content = p.Content,
                ImageUrl = p.ImageUrl,
                Price = p.Price,
                Quantity = p.Quantity,
                Categories = p.ProductCategories.Select(pc => pc.Category.Name).ToList(),
            })
            .ToList();
    }

    public async Task<ProductDto> GetByIdAsync(int id)
    {
        var product = await _productRepo.GetByIdAsync(id);

        if (product == null)
            throw new Exception("Product not found");

        return new ProductDto
        {
            Id = product.Id,
            Title = product.Title,
            Content = product.Content,
            ImageUrl = product.ImageUrl,
            Price = product.Price,
            Quantity = product.Quantity,
            Categories = product.ProductCategories.Select(pc => pc.Category.Name).ToList(),
        };
    }

    public async Task CreateAsync(CreateProductDto dto)
    {
        if (dto.CategoryIds == null || !dto.CategoryIds.Any())
            throw new Exception("Product must have at least one category");

        var categories = await _categoryRepo.GetByIdsAsync(dto.CategoryIds);

        if (categories.Count != dto.CategoryIds.Count)
            throw new Exception("Some categories not found");

        var product = new Product
        {
            Title = dto.Title,
            Content = dto.Content,
            ImageUrl = dto.ImageUrl,
            Price = dto.Price,
            Quantity = dto.Quantity,
            ProductCategories = categories
                .Select(c => new ProductCategory { CategoryId = c.Id })
                .ToList(),
        };

        await _productRepo.AddAsync(product);
    }

    public async Task UpdateAsync(int id, CreateProductDto dto)
    {
        var product = await _productRepo.GetByIdAsync(id);

        if (product == null)
            throw new Exception("Product not found");

        product.Title = dto.Title;
        product.Content = dto.Content;
        product.ImageUrl = dto.ImageUrl;
        product.Price = dto.Price;
        product.Quantity = dto.Quantity;

        await _productRepo.Update(product);

        if (dto.CategoryIds != null & dto.CategoryIds.Any())
        {
            await _productRepo.UpdateProductCategories(id, dto.CategoryIds);
        }
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _productRepo.GetByIdAsync(id);

        if (product == null)
            throw new Exception("Product not found");

        await _productRepo.Delete(product);
    }
}
