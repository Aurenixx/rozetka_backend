using backend_rozetka.Dtos;
using backend_rozetka.Helpers;
using backend_rozetka.Interfaces;
using backend_rozetka.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend_rozetka.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public sealed class OrdersController(IOrdersService ordersService) : ControllerBase
{
    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "Pending",
        "Confirmed",
        "Shipped",
        "Delivered",
        "Cancelled"
    };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderSummaryResponse>>> GetMine()
    {
        var customerId = User.GetCustomerId();
        if (customerId is null)
        {
            return Unauthorized();
        }

        var orders = await ordersService.GetCustomerOrdersAsync(customerId.Value);

        return Ok(orders.Select(ToSummaryResponse));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDetailResponse>> GetById([FromRoute] int id)
    {
        var customerId = User.GetCustomerId();
        if (customerId is null)
        {
            return Unauthorized();
        }

        var order = await ordersService.GetOrderByIdAsync(id);
        if (order is null)
        {
            return NotFound();
        }

        var isAdmin = User.IsInRole("Admin");
        if (!await ordersService.CanCustomerReadOrderAsync(order, customerId.Value, isAdmin))
        {
            return Forbid();
        }

        return Ok(ToDetailResponse(order));
    }

    [HttpPost]
    public async Task<ActionResult<OrderDetailResponse>> Create([FromBody] OrderCreateRequest request)
    {
        var customerId = User.GetCustomerId();
        if (customerId is null)
        {
            return Unauthorized();
        }

        var order = await ordersService.CreateOrderAsync(customerId.Value, request);
        if (order is null)
        {
            return BadRequest(new { message = "One or more products do not exist or have insufficient stock." });
        }

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, ToDetailResponse(order));
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<OrderDetailResponse>> UpdateStatus(
        [FromRoute] int id,
        [FromBody] OrderStatusUpdateRequest request)
    {
        if (!AllowedStatuses.Contains(request.Status))
        {
            return BadRequest(new { message = "Invalid order status." });
        }

        var order = await ordersService.GetOrderByIdAsync(id);
        if (order is null)
        {
            return NotFound();
        }

        await ordersService.UpdateStatusAsync(order, request.Status);
        order = await ordersService.GetOrderByIdAsync(id) ?? order;

        return Ok(ToDetailResponse(order));
    }

    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<AdminOrderResponse>>> GetAll(
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var orders = await ordersService.GetAllOrdersAsync(status, page, pageSize);

        return Ok(orders.Select(order => new AdminOrderResponse(
            order.Id,
            order.Status,
            order.TotalAmount,
            order.DeliveryAddress,
            order.CreatedAt,
            order.Items.Sum(item => item.Quantity),
            order.CustomerId,
            order.Customer?.Email ?? string.Empty,
            order.Items.Select(item => new OrderItemResponse(
                item.ProductId,
                item.Product?.Name ?? string.Empty,
                item.Product?.Images.FirstOrDefault(image => image.IsMain)?.ImageUrl ?? item.Product?.ImageUrl,
                item.Quantity,
                item.UnitPrice)).ToList())));
    }

    private static OrderSummaryResponse ToSummaryResponse(Order order)
    {
        return new OrderSummaryResponse(
            order.Id,
            order.Status,
            order.TotalAmount,
            order.DeliveryAddress,
            order.CreatedAt,
            order.Items.Sum(item => item.Quantity));
    }

    private static OrderDetailResponse ToDetailResponse(Order order)
    {
        return new OrderDetailResponse(
            order.Id,
            order.Status,
            order.TotalAmount,
            order.DeliveryAddress,
            order.Comment,
            order.CreatedAt,
            order.Items.Select(item => new OrderItemResponse(
                item.ProductId,
                item.Product?.Name ?? string.Empty,
                item.Product?.Images.FirstOrDefault(image => image.IsMain)?.ImageUrl ?? item.Product?.ImageUrl,
                item.Quantity,
                item.UnitPrice)).ToList());
    }
}
