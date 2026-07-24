using backend_rozetka.Dtos;
using backend_rozetka.Helpers;
using backend_rozetka.Interfaces;
using backend_rozetka.Mappings;
using backend_rozetka.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace backend_rozetka.Controllers;

[ApiController]
[Route("api/categories")]
public sealed class CategoriesController(ICategoriesService categoriesService, IProductsService productsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryResponse>>> GetAll()
    {
        var categories = await categoriesService.GetAllCategoriesAsync();

        return Ok(categories.Select(category => category.ToResponse()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDetailResponse>> GetById([FromRoute] int id)
    {
        var category = await categoriesService.GetCategoryByIdAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        return Ok(category.ToDetailResponse());
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CategoryResponse>> Create([FromBody] CategoryCreateRequest request)
    {
        if (request.ParentCategoryId is not null &&
            !await categoriesService.CategoryExistsAsync(request.ParentCategoryId.Value))
        {
            return BadRequest(new { message = "Parent category does not exist." });
        }

        var slug = SlugHelper.CreateSlug(request.Name);
        if (await categoriesService.CategorySlugExistsAsync(slug))
        {
            return Conflict(new { message = "Category with the same name already exists." });
        }

        var category = new Category
        {
            Name = request.Name.Trim(),
            Slug = slug,
            ParentCategoryId = request.ParentCategoryId
        };

        await categoriesService.AddCategoryAsync(category);

        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category.ToResponse());
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CategoryResponse>> Update(
        [FromRoute] int id,
        [FromBody] CategoryUpdateRequest request)
    {
        var category = await categoriesService.GetCategoryByIdAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        if (request.ParentCategoryId == id)
        {
            return BadRequest(new { message = "Category cannot be parent of itself." });
        }

        if (request.ParentCategoryId is not null &&
            !await categoriesService.CategoryExistsAsync(request.ParentCategoryId.Value))
        {
            return BadRequest(new { message = "Parent category does not exist." });
        }

        var slug = SlugHelper.CreateSlug(request.Name);
        if (await categoriesService.CategorySlugExistsAsync(slug, id))
        {
            return Conflict(new { message = "Category with the same name already exists." });
        }

        category.Name = request.Name.Trim();
        category.Slug = slug;
        category.ParentCategoryId = request.ParentCategoryId;
        category.UpdatedAt = DateTime.UtcNow;

        await categoriesService.UpdateCategoryAsync(category);

        return Ok(category.ToResponse());
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var category = await categoriesService.GetCategoryByIdAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        if (await categoriesService.HasProductsAsync(id) || await categoriesService.HasSubcategoriesAsync(id))
        {
            // Fetch active products in this category (paging with large pageSize to return all)
            var (products, _) = await productsService.GetProductsAsync(id, null, null, null, 1, 1000, null);
            var blockingProducts = products.Select(p => new { p.Id, p.Name, p.IsActive }).ToList();
            var blockingSubcategories = category.SubCategories?.Select(sc => new { sc.Id, sc.Name }).ToList();
            return Conflict(new { message = "Category contains products or subcategories. Delete or move them first.", blockingProducts, blockingSubcategories });
        }

        await categoriesService.DeleteCategoryAsync(category);

        return NoContent();
    }
}
