using backend_rozetka.Models;

namespace backend_rozetka.Interfaces;

public interface IProductsService
{
    Task<(IReadOnlyList<Product> Items, int TotalCount)> GetProductsAsync(
        int? categoryId,
        string? search,
        decimal? minPrice,
        decimal? maxPrice,
        int page,
        int pageSize,
        string? sortBy);
    Task<Product?> GetProductByIdAsync(int id);
    Task<bool> ProductSlugExistsAsync(string slug, int? exceptId = null);
    Task<bool> CategoryExistsAsync(int categoryId);
    Task<Product> AddProductAsync(Product product);
    Task UpdateProductAsync(Product product);
    Task DeleteProductAsync(Product product);
}
