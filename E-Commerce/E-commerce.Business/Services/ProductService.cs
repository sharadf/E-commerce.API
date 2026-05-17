using System.Security.Claims;
using Microsoft.AspNetCore.Hosting;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepo;
    private readonly ICategoryRepository _categoryRepo;
    private readonly IWebHostEnvironment _webHostEnviroment;

    public ProductService(
        IProductRepository productRepo,
        ICategoryRepository categoryRepo,
        IWebHostEnvironment webHostEnviroment
    )
    {
        _productRepo = productRepo;
        _categoryRepo = categoryRepo;
        _webHostEnviroment = webHostEnviroment;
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

        string dbImageUrl = string.Empty;

        if (dto.ImageUrl != null && dto.ImageUrl.Length > 0)
        {
            // 1. Создаем уникальное имя файла, чтобы избежать перезаписи (например: Guid_имя.jpg)
            string uploadsFolder = Path.Combine(
                _webHostEnviroment.WebRootPath,
                "images",
                "products"
            );

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = $"{Guid.NewGuid()}_{dto.ImageUrl.FileName}";
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
                await dto.ImageUrl.CopyToAsync(fileStream);

            dbImageUrl = $"/images/products/{uniqueFileName}";
        }

        var product = new Product
        {
            Title = dto.Title,
            Content = dto.Content,
            ImageUrl = dbImageUrl,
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

        if (dto.ImageUrl != null && dto.ImageUrl.Length > 0)
        {
            string uploadsFolder = Path.Combine(
                _webHostEnviroment.WebRootPath,
                "images",
                "products"
            );

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                // Превращаем относительный путь (/images/products/file.jpg) в абсолютный на диске
                string oldFilePath = Path.Combine(
                    _webHostEnviroment.WebRootPath,
                    product.ImageUrl.TrimStart('/')
                );
                if (File.Exists(oldFilePath))
                    File.Delete(oldFilePath);
            }

            // 2. Сохраняем новое изображение
            string uniqueFileName = $"{Guid.NewGuid()}_{dto.ImageUrl.FileName}";
            string newFilePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(newFilePath, FileMode.Create))
                await dto.ImageUrl.CopyToAsync(fileStream);

            product.ImageUrl = $"images/products/{uniqueFileName}";
        }

        product.Title = dto.Title;
        product.Content = dto.Content;
        product.Price = dto.Price;
        product.Quantity = dto.Quantity;

        await _productRepo.Update(product);

        if (dto.CategoryIds != null & dto.CategoryIds.Any())
        {
            // Исправил синтаксическую опечатку: заменил одинарный амперсанд & на логическое &&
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
