using backend_rozetka.Models;
using Microsoft.AspNetCore.Http;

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
    // Checks whether a product with the given slug exists.
    // By default only active products are considered; set includeInactive = true to
    // consider soft-deleted (IsActive = false) products as well.
    Task<bool> ProductSlugExistsAsync(string slug, int? exceptId = null, bool includeInactive = false);
    Task<bool> CategoryExistsAsync(int categoryId);
    Task<Product> AddProductAsync(Product product);
    Task AddProductImageAsync(int productId, IFormFile image, bool isMain = true);
    Task UpdateProductAsync(Product product);
    Task DeleteProductAsync(Product product);
}
