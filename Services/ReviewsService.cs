using backend_rozetka.Data;
using backend_rozetka.Interfaces;
using backend_rozetka.Models;
using Microsoft.EntityFrameworkCore;

namespace backend_rozetka.Services;

public sealed class ReviewsService(RozetkaDbContext context) : IReviewsService
{
    public async Task<IReadOnlyList<Review>> GetProductReviewsAsync(int productId)
    {
        return await context.Reviews
            .Include(review => review.Customer)
            .Where(review => review.ProductId == productId)
            .OrderByDescending(review => review.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> ProductExistsAsync(int productId)
    {
        return await context.Products.AnyAsync(product => product.Id == productId);
    }

    public async Task<Review> AddReviewAsync(Review review)
    {
        context.Reviews.Add(review);
        await context.SaveChangesAsync();

        return await context.Reviews
            .Include(created => created.Customer)
            .FirstAsync(created => created.Id == review.Id);
    }
}
