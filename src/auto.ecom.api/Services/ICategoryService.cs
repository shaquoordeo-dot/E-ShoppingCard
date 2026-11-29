using auto.ecom.api.Model;

namespace auto.ecom.api.Services;

public interface ICategoryService
{
    Task<List<Category>> GetAllCategoryAsync(CancellationToken cancellationToken = default);

    Task<Category?> GetCategoryByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Category> CreateCategoryAsync(Category category, CancellationToken cancellationToken = default);
    Task<Category?> UpdateCategoryAsync(int id, Category category, CancellationToken cancellationToken = default);

    Task<bool> DeleteCategoryAsync(int id, CancellationToken cancellationToken = default);
}
