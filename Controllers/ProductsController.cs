using backend_rozetka.Dtos;
using backend_rozetka.Helpers;
using backend_rozetka.Interfaces;
using backend_rozetka.Mappings;
using backend_rozetka.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backend_rozetka.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(IProductsService productsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedProductsResponse>> GetAll(
        [FromQuery] int? categoryId,
        [FromQuery] string? search,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? sortBy = null)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var (products, totalCount) = await productsService.GetProductsAsync(
            categoryId,
            search,
            minPrice,
            maxPrice,
            page,
            pageSize,
            sortBy);

        return Ok(new PagedProductsResponse(
            products.Select(product => product.ToResponse()).ToList(),
            totalCount,
            page,
            pageSize,
            (int)Math.Ceiling(totalCount / (double)pageSize)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDetailResponse>> GetById([FromRoute] int id)
    {
        var product = await productsService.GetProductByIdAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        // Hide inactive (soft-deleted) products from the public GET by id endpoint.
        // The service methods used by admin endpoints (Update/Delete) still return
        // the entity so admins can manage/reactivate products.
        if (!product.IsActive)
        {
            return NotFound();
        }

        return Ok(product.ToDetailResponse());
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductResponse>> Create([FromForm] ProductCreateForm request)
    {
        if (!await productsService.CategoryExistsAsync(request.CategoryId))
        {
            return BadRequest(new { message = "Category does not exist." });
        }

        var slug = SlugHelper.CreateSlug(request.Name);
        if (await productsService.ProductSlugExistsAsync(slug))
        {
            return Conflict(new { message = "Product with the same name already exists." });
        }

        var product = new Product
        {
            Name = request.Name.Trim(),
            Slug = slug,
            Description = request.Description?.Trim(),
            Price = request.Price,
            Stock = request.Stock,
            Brand = request.Brand.Trim(),
            CategoryId = request.CategoryId
        };

        product = await productsService.AddProductAsync(product);

        if (request.MainImage is not null)
        {
            await productsService.AddProductImageAsync(product.Id, request.MainImage, isMain: true);
            product = await productsService.GetProductByIdAsync(product.Id) ?? product;
        }

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product.ToResponse());
    }

    [HttpPut("{id:int}")]
    [Consumes("multipart/form-data")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductResponse>> Update(
        [FromRoute] int id,
        [FromForm] ProductUpdateForm request)
    {
        var product = await productsService.GetProductByIdAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        if (request.CategoryId is not null && !await productsService.CategoryExistsAsync(request.CategoryId.Value))
        {
            return BadRequest(new { message = "Category does not exist." });
        }

        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            var slug = SlugHelper.CreateSlug(request.Name);
            if (await productsService.ProductSlugExistsAsync(slug, id))
            {
                return Conflict(new { message = "Product with the same name already exists." });
            }

            product.Name = request.Name.Trim();
            product.Slug = slug;
        }

        if (request.Description is not null)
        {
            product.Description = request.Description.Trim();
        }

        product.Price = request.Price ?? product.Price;
        product.Stock = request.Stock ?? product.Stock;
        product.Brand = request.Brand?.Trim() ?? product.Brand;
        product.CategoryId = request.CategoryId ?? product.CategoryId;
        product.IsActive = request.IsActive ?? product.IsActive;
        product.UpdatedAt = DateTime.UtcNow;

        await productsService.UpdateProductAsync(product);

        if (request.MainImage is not null)
        {
            await productsService.AddProductImageAsync(product.Id, request.MainImage, isMain: true);
        }

        product = await productsService.GetProductByIdAsync(id) ?? product;

        return Ok(product.ToResponse());
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var product = await productsService.GetProductByIdAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        // To allow creating a new product with the same slug after soft-delete,
        // update the slug of the soft-deleted product so the unique index on Slug
        // does not block future inserts. Use a timestamp to avoid collisions.
        product.Slug = product.Slug + "-deleted-" + product.Id + "-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;
        await productsService.UpdateProductAsync(product);

        return NoContent();
    }
}
