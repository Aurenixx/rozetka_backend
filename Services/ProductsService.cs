using backend_rozetka.Data;
using backend_rozetka.Interfaces;
using backend_rozetka.Models;
using Microsoft.EntityFrameworkCore;

namespace backend_rozetka.Services;

public sealed class ProductsService(RozetkaDbContext context) : IProductsService
{
    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetProductsAsync(
        int? categoryId,
        string? search,
        decimal? minPrice,
        decimal? maxPrice,
        int page,
        int pageSize,
        string? sortBy)
    {
        var query = context.Products
            .Include(product => product.Category)
            .Include(product => product.Images)
            .Include(product => product.Reviews)
            .Where(product => product.IsActive)
            .AsQueryable();

        if (categoryId is not null)
        {
            query = query.Where(product => product.CategoryId == categoryId);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(product =>
                product.Name.Contains(term) ||
                product.Brand.Contains(term) ||
                (product.Description != null && product.Description.Contains(term)));
        }

        if (minPrice is not null)
        {
            query = query.Where(product => product.Price >= minPrice);
        }

        if (maxPrice is not null)
        {
            query = query.Where(product => product.Price <= maxPrice);
        }

        query = sortBy?.ToLowerInvariant() switch
        {
            "price_asc" => query.OrderBy(product => product.Price),
            "price_desc" => query.OrderByDescending(product => product.Price),
            "new" => query.OrderByDescending(product => product.CreatedAt),
            "name_desc" => query.OrderByDescending(product => product.Name),
            _ => query.OrderBy(product => product.Name)
        };

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        return await context.Products
            .Include(product => product.Category)
            .Include(product => product.Images)
            .Include(product => product.Reviews)
            .FirstOrDefaultAsync(product => product.Id == id);
    }

    public async Task<bool> ProductSlugExistsAsync(string slug, int? exceptId = null)
    {
        return await context.Products.AnyAsync(product =>
            product.Slug == slug && (exceptId == null || product.Id != exceptId));
    }

    public async Task<bool> CategoryExistsAsync(int categoryId)
    {
        return await context.Categories.AnyAsync(category => category.Id == categoryId);
    }

    public async Task<Product> AddProductAsync(Product product)
    {
        context.Products.Add(product);
        await context.SaveChangesAsync();

        return await GetProductByIdAsync(product.Id) ?? product;
    }

    public async Task UpdateProductAsync(Product product)
    {
        context.Products.Update(product);
        await context.SaveChangesAsync();
    }

    public async Task DeleteProductAsync(Product product)
    {
        context.Products.Remove(product);
        await context.SaveChangesAsync();
    }
}
