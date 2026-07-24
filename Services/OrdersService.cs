using backend_rozetka.Data;
using backend_rozetka.Dtos;
using backend_rozetka.Interfaces;
using backend_rozetka.Models;
using Microsoft.EntityFrameworkCore;

namespace backend_rozetka.Services;

public sealed class OrdersService(RozetkaDbContext context) : IOrdersService
{
    public async Task<IReadOnlyList<Order>> GetCustomerOrdersAsync(int customerId)
    {
        return await context.Orders
            .Include(order => order.Items)
            .Where(order => order.CustomerId == customerId)
            .OrderByDescending(order => order.CreatedAt)
            .ToListAsync();
    }

    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        return await context.Orders
            .Include(order => order.Customer)
            .Include(order => order.Items)
            .ThenInclude(item => item.Product)
            .ThenInclude(product => product!.Images)
            .FirstOrDefaultAsync(order => order.Id == id);
    }

    public async Task<Order?> CreateOrderAsync(int customerId, OrderCreateRequest request)
    {
        var productIds = request.Items.Select(item => item.ProductId).Distinct().ToList();
        var products = await context.Products
            .Where(product => productIds.Contains(product.Id) && product.IsActive)
            .ToDictionaryAsync(product => product.Id);

        if (products.Count != productIds.Count)
        {
            return null;
        }

        foreach (var item in request.Items)
        {
            if (products[item.ProductId].Stock < item.Quantity)
            {
                return null;
            }
        }

        var order = new Order
        {
            CustomerId = customerId,
            DeliveryAddress = request.DeliveryAddress.Trim(),
            Comment = request.Comment?.Trim()
        };

        foreach (var requestItem in request.Items)
        {
            var product = products[requestItem.ProductId];
            product.Stock -= requestItem.Quantity;

            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = requestItem.Quantity,
                UnitPrice = product.Price
            });
        }

        order.TotalAmount = order.Items.Sum(item => item.UnitPrice * item.Quantity);

        context.Orders.Add(order);
        await context.SaveChangesAsync();

        return await GetOrderByIdAsync(order.Id);
    }

    public Task<bool> CanCustomerReadOrderAsync(Order order, int customerId, bool isAdmin)
    {
        return Task.FromResult(isAdmin || order.CustomerId == customerId);
    }

    public async Task UpdateStatusAsync(Order order, string status)
    {
        order.Status = status;
        await context.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<Order>> GetAllOrdersAsync(string? status, int page, int pageSize)
    {
        var query = context.Orders
            .Include(order => order.Customer)
            .Include(order => order.Items)
            .ThenInclude(item => item.Product)
            .ThenInclude(product => product!.Images)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(order => order.Status == status);
        }

        return await query
            .OrderByDescending(order => order.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
}
