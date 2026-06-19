using System.ComponentModel.DataAnnotations;

namespace backend_rozetka.Dtos;

public sealed record CustomerProfileResponse(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string? PhoneNumber,
    string? Address,
    DateTime CreatedAt);

public sealed record CustomerUpdateRequest(
    [Required, StringLength(80, MinimumLength = 2)] string FirstName,
    [Required, StringLength(80, MinimumLength = 2)] string LastName,
    [Phone, StringLength(40)] string? PhoneNumber,
    [StringLength(500)] string? Address);

public sealed record CustomerListResponse(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string Role,
    DateTime CreatedAt);
