namespace GameStore.Api.Models.Entities;

public class OrderItem
{
   
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public int OrderId { get; set; }
    public int GameId { get; set; }

    public Order? Order { get; set; }
    public Game? Game { get; set; }
}
