using backend_rozetka.Dtos;
using backend_rozetka.Models;

namespace backend_rozetka.Mappings;

public static class ProductMapper
{
    public static ProductResponse ToResponse(this Product product)
    {
        var reviews = product.Reviews;

        return new ProductResponse(
            product.Id,
            product.Name,
            product.Price,
            product.Stock,
            product.Brand,
            product.CategoryId,
            product.Category?.Name ?? string.Empty,
            product.Images.FirstOrDefault(image => image.IsMain)?.ImageUrl ?? product.ImageUrl,
            reviews.Count == 0 ? 0 : Math.Round(reviews.Average(review => review.Rating), 1),
            reviews.Count);
    }

    public static ProductDetailResponse ToDetailResponse(this Product product)
    {
        var reviews = product.Reviews;

        return new ProductDetailResponse(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Stock,
            product.Brand,
            product.IsActive,
            product.CategoryId,
            product.Category?.Name ?? string.Empty,
            product.Images
                .OrderByDescending(image => image.IsMain)
                .Select(image => new ProductImageResponse(image.Id, image.ImageUrl, image.IsMain))
                .ToList(),
            reviews.Count == 0 ? 0 : Math.Round(reviews.Average(review => review.Rating), 1),
            reviews.Count);
    }
}
