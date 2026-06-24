using GameStore.Api.Data;
using GameStore.Api.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderItemsController(GameStoreDbContext context) : ControllerBase
{
    private readonly GameStoreDbContext context = context;

    [HttpGet]
    public async Task<IActionResult> GetAllOrderItems()
    {
        var orderItems = await context.OrderItems
            .Include(oi => oi.Order)
            .Include(oi => oi.Game)
            .ToListAsync();

        return Ok(orderItems);
    }

    [HttpGet("{orderId}/{gameId}")]
    public async Task<IActionResult> GetOrderItemById(int orderId, int gameId)
    {
        var orderItem = await context.OrderItems
            .Include(oi => oi.Order)
            .Include(oi => oi.Game)
            .FirstOrDefaultAsync(oi => oi.OrderId == orderId && oi.GameId == gameId);

        if (orderItem is null)
        {
            return NotFound();
        }

        return Ok(orderItem);
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrderItem([FromBody] OrderItem orderItem)
    {
        context.OrderItems.Add(orderItem);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOrderItemById), new { orderId = orderItem.OrderId, gameId = orderItem.GameId }, orderItem);
    }

    [HttpPut("{orderId}/{gameId}")]
    public async Task<IActionResult> UpdateOrderItem(int orderId, int gameId, [FromBody] OrderItem updatedOrderItem)
    {
        var orderItem = await context.OrderItems.FirstOrDefaultAsync(oi => oi.OrderId == orderId && oi.GameId == gameId);
        if (orderItem is null)
        {
            return NotFound();
        }

        orderItem.Quantity = updatedOrderItem.Quantity;
        orderItem.UnitPrice = updatedOrderItem.UnitPrice;

        await context.SaveChangesAsync();

        return Ok(orderItem);
    }

    [HttpDelete("{orderId}/{gameId}")]
    public async Task<IActionResult> DeleteOrderItem(int orderId, int gameId)
    {
        var orderItem = await context.OrderItems.FirstOrDefaultAsync(oi => oi.OrderId == orderId && oi.GameId == gameId);
        if (orderItem is null)
        {
            return NotFound();
        }

        context.OrderItems.Remove(orderItem);
        await context.SaveChangesAsync();

        return Ok("Order item deleted successfully");
    }
}
