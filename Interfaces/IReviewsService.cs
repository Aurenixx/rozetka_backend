using backend_rozetka.Models;

namespace backend_rozetka.Interfaces;

public interface IReviewsService
{
    Task<IReadOnlyList<Review>> GetProductReviewsAsync(int productId);
    Task<bool> ProductExistsAsync(int productId);
    Task<Review> AddReviewAsync(Review review);
}
