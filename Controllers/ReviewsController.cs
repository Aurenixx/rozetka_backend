using backend_rozetka.Dtos;
using backend_rozetka.Helpers;
using backend_rozetka.Interfaces;
using backend_rozetka.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend_rozetka.Controllers;

[ApiController]
[Route("api/products/{productId:int}/reviews")]
public sealed class ReviewsController(IReviewsService reviewsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReviewResponse>>> GetReviews([FromRoute] int productId)
    {
        if (!await reviewsService.ProductExistsAsync(productId))
        {
            return NotFound();
        }

        var reviews = await reviewsService.GetProductReviewsAsync(productId);

        return Ok(reviews.Select(ToResponse));
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ReviewResponse>> Create(
        [FromRoute] int productId,
        [FromBody] ReviewCreateRequest request)
    {
        if (!await reviewsService.ProductExistsAsync(productId))
        {
            return NotFound();
        }

        var customerId = User.GetCustomerId();
        if (customerId is null)
        {
            return Unauthorized();
        }

        var review = await reviewsService.AddReviewAsync(new Review
        {
            ProductId = productId,
            CustomerId = customerId.Value,
            Rating = request.Rating,
            Comment = request.Comment?.Trim()
        });

        return Created(string.Empty, ToResponse(review));
    }

    private static ReviewResponse ToResponse(Review review)
    {
        var customerName = review.Customer is null
            ? string.Empty
            : $"{review.Customer.FirstName} {(string.IsNullOrWhiteSpace(review.Customer.LastName) ? string.Empty : review.Customer.LastName[..1])}.";

        return new ReviewResponse(
            review.Id,
            review.Rating,
            review.Comment,
            review.CreatedAt,
            customerName);
    }
}
