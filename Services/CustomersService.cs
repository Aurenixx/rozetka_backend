using backend_rozetka.Data;
using backend_rozetka.Interfaces;
using backend_rozetka.Models;
using Microsoft.EntityFrameworkCore;

namespace backend_rozetka.Services;

public sealed class CustomersService(RozetkaDbContext context) : ICustomersService
{
    public async Task<Customer?> GetByEmailAsync(string email)
    {
        return await context.Customers.FirstOrDefaultAsync(customer => customer.Email == email);
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await context.Customers.FirstOrDefaultAsync(customer => customer.Id == id);
    }

    public async Task<IReadOnlyList<Customer>> GetAllAsync()
    {
        return await context.Customers
            .OrderBy(customer => customer.Email)
            .ToListAsync();
    }

    public async Task<Customer> AddAsync(Customer customer)
    {
        context.Customers.Add(customer);
        await context.SaveChangesAsync();

        return customer;
    }

    public async Task UpdateAsync(Customer customer)
    {
        context.Customers.Update(customer);
        await context.SaveChangesAsync();
    }
}
