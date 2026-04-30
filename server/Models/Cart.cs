namespace server.Models;

public class Cart
{
  public int Id { get; set; }
  public string CartKey { get; set; } = string.Empty;
  public DateTime CreatedAt { get; set; }
  public DateTime UpdatedAt { get; set; }

  public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}
