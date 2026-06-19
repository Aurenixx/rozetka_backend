using backend_rozetka.Dtos;
using backend_rozetka.Helpers;
using backend_rozetka.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend_rozetka.Controllers;

[ApiController]
[Route("api/customers")]
[Authorize]
public sealed class CustomersController(ICustomersService customersService) : ControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult<CustomerProfileResponse>> GetMe()
    {
        var customer = await GetCurrentCustomerAsync();
        if (customer is null)
        {
            return Unauthorized();
        }

        return Ok(new CustomerProfileResponse(
            customer.Id,
            customer.FirstName,
            customer.LastName,
            customer.Email,
            customer.PhoneNumber,
            customer.Address,
            customer.CreatedAt));
    }

    [HttpPut("me")]
    public async Task<ActionResult<CustomerProfileResponse>> UpdateMe([FromBody] CustomerUpdateRequest request)
    {
        var customer = await GetCurrentCustomerAsync();
        if (customer is null)
        {
            return Unauthorized();
        }

        customer.FirstName = request.FirstName.Trim();
        customer.LastName = request.LastName.Trim();
        customer.PhoneNumber = request.PhoneNumber?.Trim();
        customer.Address = request.Address?.Trim();
        await customersService.UpdateAsync(customer);

        return Ok(new CustomerProfileResponse(
            customer.Id,
            customer.FirstName,
            customer.LastName,
            customer.Email,
            customer.PhoneNumber,
            customer.Address,
            customer.CreatedAt));
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<CustomerListResponse>>> GetAll()
    {
        var customers = await customersService.GetAllAsync();

        return Ok(customers.Select(customer => new CustomerListResponse(
            customer.Id,
            customer.FirstName,
            customer.LastName,
            customer.Email,
            customer.Role,
            customer.CreatedAt)));
    }

    private async Task<Models.Customer?> GetCurrentCustomerAsync()
    {
        var customerId = User.GetCustomerId();
        return customerId is null ? null : await customersService.GetByIdAsync(customerId.Value);
    }
}
