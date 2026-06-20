namespace SmartAdmin.Domain.Models;

public class CartItem
{
    public int ProductId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string NameFr { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public string? Brand { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal LineTotal => Price * Quantity;
}
