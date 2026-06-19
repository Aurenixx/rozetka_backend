using backend_rozetka.Models;

namespace backend_rozetka.Interfaces;

public interface ICustomersService
{
    Task<Customer?> GetByEmailAsync(string email);
    Task<Customer?> GetByIdAsync(int id);
    Task<IReadOnlyList<Customer>> GetAllAsync();
    Task<Customer> AddAsync(Customer customer);
    Task UpdateAsync(Customer customer);
}
