using System.ComponentModel.DataAnnotations;

namespace backend_rozetka.Dtos;

public sealed record CategoryCreateRequest(
    [Required, StringLength(120, MinimumLength = 2)] string Name,
    [StringLength(1000)] string? Description,
    [Url, StringLength(500)] string? ImageUrl,
    int? ParentCategoryId);

public sealed record CategoryUpdateRequest(
    [Required, StringLength(120, MinimumLength = 2)] string Name,
    [StringLength(1000)] string? Description,
    [Url, StringLength(500)] string? ImageUrl,
    int? ParentCategoryId);

public sealed record CategoryResponse(
    int Id,
    string Name,
    string? Description,
    string? ImageUrl,
    int? ParentCategoryId);

public sealed record CategoryDetailResponse(
    int Id,
    string Name,
    string? Description,
    string? ImageUrl,
    int? ParentCategoryId,
    IReadOnlyList<CategoryShortResponse> SubCategories);

public sealed record CategoryShortResponse(int Id, string Name);
