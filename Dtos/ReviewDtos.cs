using System.ComponentModel.DataAnnotations;

namespace backend_rozetka.Dtos;

public sealed record ReviewCreateRequest(
    [Range(1, 5)] int Rating,
    [StringLength(2000)] string? Comment);

public sealed record ReviewResponse(
    int Id,
    int Rating,
    string? Comment,
    DateTime CreatedAt,
    string CustomerName);
