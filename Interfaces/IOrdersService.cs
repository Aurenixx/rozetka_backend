using backend_rozetka.Dtos;
using backend_rozetka.Models;

namespace backend_rozetka.Interfaces;

public interface IOrdersService
{
    Task<IReadOnlyList<Order>> GetCustomerOrdersAsync(int customerId);
    Task<Order?> GetOrderByIdAsync(int id);
    Task<Order?> CreateOrderAsync(int customerId, OrderCreateRequest request);
    Task<bool> CanCustomerReadOrderAsync(Order order, int customerId, bool isAdmin);
    Task UpdateStatusAsync(Order order, string status);
    Task<IReadOnlyList<Order>> GetAllOrdersAsync(string? status, int page, int pageSize);
}
