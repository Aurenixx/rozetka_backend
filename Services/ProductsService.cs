using backend_rozetka.Data;
using backend_rozetka.Interfaces;
using backend_rozetka.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Http;
using System.IO;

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

    public async Task<bool> ProductSlugExistsAsync(string slug, int? exceptId = null, bool includeInactive = false)
    {
        // By default only consider active products when checking slug uniqueness.
        // If includeInactive is true, consider both active and inactive products.
        return await context.Products.AnyAsync(product =>
            product.Slug == slug
            && (includeInactive || product.IsActive)
            && (exceptId == null || product.Id != exceptId));
    }

    public async Task<bool> CategoryExistsAsync(int categoryId)
    {
        return await context.Categories.AnyAsync(category => category.Id == categoryId);
    }

    public async Task<Product> AddProductAsync(Product product)
    {
        // Ensure slug uniqueness in a best-effort way before inserting to avoid
        // violating the unique index on Products.Slug. This handles races and
        // existing soft-deleted rows that may still have the original slug.
        var originalSlug = product.Slug;
        var suffix = 0;

        // First, try to pick a slug that does not currently exist.
        while (await context.Products.AnyAsync(p => p.Slug == product.Slug))
        {
            suffix++;
            product.Slug = originalSlug + "-" + suffix;
        }

        context.Products.Add(product);

        const int maxSaveAttempts = 3;
        for (int attempt = 0; attempt < maxSaveAttempts; attempt++)
        {
            try
            {
                await context.SaveChangesAsync();
                return await GetProductByIdAsync(product.Id) ?? product;
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqliteException sqliteEx && sqliteEx.SqliteErrorCode == 19)
            {
                // UNIQUE constraint failed: Products.Slug
                // Another process created the same slug concurrently. Try to pick
                // a new unique slug and retry a few times.
                suffix++;
                product.Slug = originalSlug + "-" + suffix + "-" + Guid.NewGuid().ToString("N").Substring(0, 6);

                if (attempt == maxSaveAttempts - 1)
                {
                    // Re-throw after exhausting retries so the caller can handle it.
                    throw;
                }
                // Update the tracked entity's slug and retry SaveChanges.
            }
        }

        // Fallback - should not reach here.
        return product;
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

    public async Task AddProductImageAsync(int productId, IFormFile image, bool isMain = true)
    {
        var product = await GetProductByIdAsync(productId);
        if (product is null)
            throw new InvalidOperationException("Product not found");

        var imagesDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");
        Directory.CreateDirectory(imagesDir);

        var ext = Path.GetExtension(image.FileName);
        var fileName = product.Slug + "-" + Guid.NewGuid().ToString("N") + ext;
        var filePath = Path.Combine(imagesDir, fileName);

        await using (var stream = File.Create(filePath))
        {
            await image.CopyToAsync(stream);
        }

        // If marking as main, unset other main images
        if (isMain)
        {
            foreach (var img in product.Images)
            {
                img.IsMain = false;
            }
        }

        var imageUrl = "/images/products/" + fileName;
        var productImage = new ProductImage { ImageUrl = imageUrl, IsMain = isMain, ProductId = productId };
        context.ProductImages.Add(productImage);
        await context.SaveChangesAsync();
    }
}
