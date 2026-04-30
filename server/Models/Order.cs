namespace server.Models;

public class Order
{
  public int Id { get; set; }
  public string OrderNumber { get; set; } = string.Empty;
  public string CustomerName { get; set; } = string.Empty;
  public string Email { get; set; } = string.Empty;
  public string Phone { get; set; } = string.Empty;
  public string ShippingAddress { get; set; } = string.Empty;
  public string Status { get; set; } = string.Empty;
  public decimal TotalAmount { get; set; }
  public DateTime CreatedAt { get; set; }

  public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
