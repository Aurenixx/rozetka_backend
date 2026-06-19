using backend_rozetka.Dtos;
using backend_rozetka.Models;

namespace backend_rozetka.Mappings;

public static class CategoryMapper
{
    public static CategoryResponse ToResponse(this Category category)
    {
        return new CategoryResponse(
            category.Id,
            category.Name,
            category.Description,
            category.ImageUrl,
            category.ParentCategoryId);
    }

    public static CategoryDetailResponse ToDetailResponse(this Category category)
    {
        return new CategoryDetailResponse(
            category.Id,
            category.Name,
            category.Description,
            category.ImageUrl,
            category.ParentCategoryId,
            category.SubCategories.Select(subCategory => subCategory.ToShortResponse()).ToList());
    }

    public static CategoryShortResponse ToShortResponse(this Category category)
    {
        return new CategoryShortResponse(category.Id, category.Name);
    }
}
