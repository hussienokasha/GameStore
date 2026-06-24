using GameStore.Api.Data;
using GameStore.Api.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(GameStoreDbContext context) : ControllerBase
{
    private readonly GameStoreDbContext context = context;

    [HttpGet]
    public async Task<IActionResult> GetAllOrders()
    {
        var orders = await context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems!)
                .ThenInclude(oi => oi.Game!)
            .ToListAsync();

        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrderById(int id)
    {
        var order = await context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems!)
                .ThenInclude(oi => oi.Game!)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null)
        {
            return NotFound();
        }

        return Ok(order);
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] Order order)
    {
        context.Orders.Add(order);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOrder(int id, [FromBody] Order updatedOrder)
    {
        var order = await context.Orders.FirstOrDefaultAsync(o => o.Id == id);
        if (order is null)
        {
            return NotFound();
        }

        order.OrderDate = updatedOrder.OrderDate;
        order.TotalPrice = updatedOrder.TotalPrice;
        order.CustomerId = updatedOrder.CustomerId;

        await context.SaveChangesAsync();

        return Ok(order);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var order = await context.Orders.FirstOrDefaultAsync(o => o.Id == id);
        if (order is null)
        {
            return NotFound();
        }

        context.Orders.Remove(order);
        await context.SaveChangesAsync();

        return Ok("Order deleted successfully");
    }
}
