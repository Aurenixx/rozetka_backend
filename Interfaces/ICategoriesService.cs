using backend_rozetka.Models;

namespace backend_rozetka.Interfaces;

public interface ICategoriesService
{
    Task<IReadOnlyList<Category>> GetAllCategoriesAsync();
    Task<Category?> GetCategoryByIdAsync(int id);
    Task<bool> CategoryExistsAsync(int id);
    Task<bool> CategorySlugExistsAsync(string slug, int? exceptId = null);
    Task<Category> AddCategoryAsync(Category category);
    Task UpdateCategoryAsync(Category category);
    Task DeleteCategoryAsync(Category category);
    Task<bool> HasProductsAsync(int categoryId);
    Task<bool> HasSubcategoriesAsync(int categoryId);
}
