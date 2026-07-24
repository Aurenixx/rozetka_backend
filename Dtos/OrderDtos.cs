using System.ComponentModel.DataAnnotations;

namespace backend_rozetka.Dtos;

public sealed record OrderCreateRequest(
    [Required, StringLength(500, MinimumLength = 5)] string DeliveryAddress,
    [StringLength(1000)] string? Comment,
    [Required, MinLength(1)] IReadOnlyList<OrderItemCreateRequest> Items);

public sealed record OrderItemCreateRequest(
    [Range(1, int.MaxValue)] int ProductId,
    [Range(1, 1000)] int Quantity);

public sealed record OrderSummaryResponse(
    int Id,
    string Status,
    decimal TotalAmount,
    string DeliveryAddress,
    DateTime CreatedAt,
    int ItemCount);

public sealed record OrderDetailResponse(
    int Id,
    string Status,
    decimal TotalAmount,
    string DeliveryAddress,
    string? Comment,
    DateTime CreatedAt,
    IReadOnlyList<OrderItemResponse> Items);

public sealed record OrderItemResponse(
    int ProductId,
    string ProductName,
    string? ImageUrl,
    int Quantity,
    decimal UnitPrice);

public sealed record OrderStatusUpdateRequest(
    [Required] string Status);

public sealed record AdminOrderResponse(
    int Id,
    string Status,
    decimal TotalAmount,
    string DeliveryAddress,
    DateTime CreatedAt,
    int ItemCount,
    int CustomerId,
    string CustomerEmail,
    IReadOnlyList<OrderItemResponse> Items);
