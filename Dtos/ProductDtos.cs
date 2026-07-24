using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace backend_rozetka.Dtos;

public sealed record ProductCreateRequest(
    [Required, StringLength(160, MinimumLength = 2)] string Name,
    [StringLength(2000)] string? Description,
    [Range(typeof(decimal), "0.01", "999999999")] decimal Price,
    [Range(0, 1000000)] int Stock,
    [Required, StringLength(100)] string Brand,
    [Range(1, int.MaxValue)] int CategoryId);

public sealed record ProductUpdateRequest(
    [StringLength(160, MinimumLength = 2)] string? Name,
    [StringLength(2000)] string? Description,
    [Range(typeof(decimal), "0.01", "999999999")] decimal? Price,
    [Range(0, 1000000)] int? Stock,
    [StringLength(100)] string? Brand,
    [Range(1, int.MaxValue)] int? CategoryId,
    bool? IsActive);

public sealed class ProductCreateForm
{
    [Required, StringLength(160, MinimumLength = 2)] public string Name { get; set; } = string.Empty;
    [StringLength(2000)] public string? Description { get; set; }
    [Range(typeof(decimal), "0.01", "999999999")] public decimal Price { get; set; }
    [Range(0, 1000000)] public int Stock { get; set; }
    [Required, StringLength(100)] public string Brand { get; set; } = string.Empty;
    [Range(1, int.MaxValue)] public int CategoryId { get; set; }
    public IFormFile? MainImage { get; set; }
}

public sealed class ProductUpdateForm
{
    [StringLength(160, MinimumLength = 2)] public string? Name { get; set; }
    [StringLength(2000)] public string? Description { get; set; }
    [Range(typeof(decimal), "0.01", "999999999")] public decimal? Price { get; set; }
    [Range(0, 1000000)] public int? Stock { get; set; }
    [StringLength(100)] public string? Brand { get; set; }
    [Range(1, int.MaxValue)] public int? CategoryId { get; set; }
    public bool? IsActive { get; set; }
    public IFormFile? MainImage { get; set; }
}

public sealed record ProductResponse(
    int Id,
    string Name,
    decimal Price,
    int Stock,
    string Brand,
    int CategoryId,
    string CategoryName,
    string? MainImageUrl,
    double AvgRating,
    int ReviewCount);

public sealed record ProductDetailResponse(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    string Brand,
    bool IsActive,
    int CategoryId,
    string CategoryName,
    IReadOnlyList<ProductImageResponse> Images,
    double AvgRating,
    int ReviewCount);

public sealed record ProductImageResponse(int Id, string ImageUrl, bool IsMain);

public sealed record PagedProductsResponse(
    IReadOnlyList<ProductResponse> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages);
