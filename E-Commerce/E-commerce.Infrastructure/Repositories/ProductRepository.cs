using Microsoft.EntityFrameworkCore;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _context
            .Products.Include(p => p.ProductCategories)
            .ThenInclude(pc => pc.Category)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context
            .Products.Include(p => p.ProductCategories)
            .ThenInclude(pc => pc.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Product> AddAsync(Product product)
    {
        _context.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task Update(Product product)
    {
        _context.Update(product);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateProductCategories(int productId, List<int> categoryIds)
    {
        var existing = _context.ProductCategories.Where(pc => pc.ProductId == productId);

        _context.ProductCategories.RemoveRange(existing);

        var newRelations = categoryIds.Select(catId => new ProductCategory
        {
            ProductId = productId,
            CategoryId = catId,
        });

        await _context.ProductCategories.AddRangeAsync(newRelations);
        await _context.SaveChangesAsync();
    }

    public async Task Delete(Product product)
    {
        _context.Remove(product);
        await _context.SaveChangesAsync();
    }
}
