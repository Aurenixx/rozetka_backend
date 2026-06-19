using System.ComponentModel.DataAnnotations;

namespace backend_rozetka.Dtos;

public sealed record RegisterRequest(
    [Required, StringLength(80, MinimumLength = 2)] string FirstName,
    [Required, StringLength(80, MinimumLength = 2)] string LastName,
    [Required, EmailAddress, StringLength(160)] string Email,
    [Required, StringLength(100, MinimumLength = 6)] string Password,
    [Phone, StringLength(40)] string? PhoneNumber);

public sealed record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public sealed record AuthResponse(string Token, CustomerAuthResponse Customer);

public sealed record CustomerAuthResponse(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string Role);
