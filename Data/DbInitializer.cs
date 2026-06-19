using backend_rozetka.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend_rozetka.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(RozetkaDbContext db)
    {
        if (await db.Customers.AnyAsync(customer => customer.Role == "Admin"))
        {
            return;
        }

        var admin = new Customer
        {
            FirstName = "Admin",
            LastName = "User",
            Email = "admin@example.com",
            Role = "Admin"
        };

        admin.PasswordHash = new PasswordHasher<Customer>().HashPassword(admin, "Admin123!");

        db.Customers.Add(admin);
        await db.SaveChangesAsync();
    }
}
