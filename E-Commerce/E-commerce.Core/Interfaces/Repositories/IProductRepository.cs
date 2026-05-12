public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product> GetByIdAsync(int id);
    Task<Product> AddAsync(Product product);
    Task Update(Product product);
    Task UpdateProductCategories(int productId, List<int> categoryIds);
    Task Delete(Product product);

}
