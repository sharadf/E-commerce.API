public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<Category> AddAsync(Category category);
    Task Update(Category category);
    Task<List<Category>> GetByIdsAsync(List<int> ids);
    Task Delete(Category category);
}
