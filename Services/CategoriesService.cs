using backend_rozetka.Data;
using backend_rozetka.Interfaces;
using backend_rozetka.Models;
using Microsoft.EntityFrameworkCore;

namespace backend_rozetka.Services;

public sealed class CategoriesService(RozetkaDbContext context) : ICategoriesService
{
    public async Task<IReadOnlyList<Category>> GetAllCategoriesAsync()
    {
        return await context.Categories
            .Include(category => category.Products)
            .Include(category => category.SubCategories)
            .OrderBy(category => category.Name)
            .ToListAsync();
    }

    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        // Do not include Products to avoid tracking child entities during delete operations.
        return await context.Categories
            .Include(category => category.SubCategories)
            .FirstOrDefaultAsync(category => category.Id == id);
    }

    public async Task<bool> CategoryExistsAsync(int id)
    {
        return await context.Categories.AnyAsync(category => category.Id == id);
    }

    public async Task<bool> CategorySlugExistsAsync(string slug, int? exceptId = null)
    {
        return await context.Categories.AnyAsync(category =>
            category.Slug == slug && (exceptId == null || category.Id != exceptId));
    }

    public async Task<Category> AddCategoryAsync(Category category)
    {
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        return category;
    }

    public async Task UpdateCategoryAsync(Category category)
    {
        context.Categories.Update(category);
        await context.SaveChangesAsync();
    }

    public async Task DeleteCategoryAsync(Category category)
    {
        // Remove any soft-deleted (inactive) products first to avoid FK constraint
        // violations. Active products should block deletion and be handled by caller.
        using var transaction = await context.Database.BeginTransactionAsync();
        try
        {
            var inactiveProducts = await context.Products
                .Where(p => p.CategoryId == category.Id && !p.IsActive)
                .ToListAsync();

            if (inactiveProducts.Count > 0)
            {
                context.Products.RemoveRange(inactiveProducts);
                await context.SaveChangesAsync();
            }

            context.Categories.Remove(category);
            await context.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> HasProductsAsync(int categoryId)
    {
        // Only active products should block deletion.
        return await context.Products.AnyAsync(p => p.CategoryId == categoryId && p.IsActive);
    }

    public async Task<bool> HasSubcategoriesAsync(int categoryId)
    {
        return await context.Categories.AnyAsync(c => c.ParentCategoryId == categoryId);
    }
}
