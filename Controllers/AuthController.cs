using backend_rozetka.Dtos;
using backend_rozetka.Interfaces;
using backend_rozetka.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace backend_rozetka.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    ICustomersService customersService,
    IAuthService authService) : ControllerBase
{
    private readonly PasswordHasher<Customer> _passwordHasher = new();

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        if (await customersService.GetByEmailAsync(request.Email) is not null)
        {
            return Conflict(new { message = "Email is already taken." });
        }

        var customer = new Customer
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            PhoneNumber = request.PhoneNumber?.Trim(),
            Role = "Customer"
        };

        customer.PasswordHash = _passwordHasher.HashPassword(customer, request.Password);
        await customersService.AddAsync(customer);

        return Created(string.Empty, ToAuthResponse(customer));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        var customer = await customersService.GetByEmailAsync(request.Email.Trim().ToLowerInvariant());
        if (customer is null)
        {
            return Unauthorized();
        }

        var result = _passwordHasher.VerifyHashedPassword(customer, customer.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized();
        }

        return Ok(ToAuthResponse(customer));
    }

    private AuthResponse ToAuthResponse(Customer customer)
    {
        return new AuthResponse(
            authService.CreateToken(customer),
            new CustomerAuthResponse(
                customer.Id,
                customer.FirstName,
                customer.LastName,
                customer.Email,
                customer.Role));
    }
}
