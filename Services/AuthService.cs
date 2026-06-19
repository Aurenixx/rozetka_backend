using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using backend_rozetka.Interfaces;
using backend_rozetka.Models;
using Microsoft.IdentityModel.Tokens;

namespace backend_rozetka.Services;

public sealed class AuthService(IConfiguration configuration) : IAuthService
{
    public string CreateToken(Customer customer)
    {
        var secretKey = configuration["JwtSettings:SecretKey"]
            ?? "super-secret-key-minimum-32-characters-2026!!";
        var issuer = configuration["JwtSettings:Issuer"] ?? "ShopApi";
        var audience = configuration["JwtSettings:Audience"] ?? "ShopClient";
        var expiresInDays = int.TryParse(configuration["JwtSettings:ExpiresInDays"], out var days)
            ? days
            : 7;

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, customer.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Sub, customer.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, customer.Email),
            new Claim(ClaimTypes.Role, customer.Role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: DateTime.UtcNow.AddDays(expiresInDays),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
