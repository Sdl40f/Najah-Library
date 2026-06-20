using System.Text.Json;
using SmartAdmin.Domain.Models;
using SmartAdmin.Services.Interfaces;

namespace SmartAdmin.Services.Implementations;

public class CartService(IHttpContextAccessor httpContextAccessor) : ICartService
{
    private const string CartKey = "SmartAdmin_Cart";
    private ISession Session => httpContextAccessor.HttpContext!.Session;

    public List<CartItem> GetCart()
    {
        var json = Session.GetString(CartKey);
        return string.IsNullOrEmpty(json)
            ? new List<CartItem>()
            : JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
    }

    private void SaveCart(List<CartItem> cart) =>
        Session.SetString(CartKey, JsonSerializer.Serialize(cart));

    public void AddItem(int productId, string nameAr, string nameFr, decimal price, string? imageUrl, string? brand, int quantity = 1)
    {
        var cart = GetCart();
        var existing = cart.FirstOrDefault(x => x.ProductId == productId);
        if (existing != null)
            existing.Quantity += quantity;
        else
            cart.Add(new CartItem { ProductId = productId, NameAr = nameAr, NameFr = nameFr, Price = price, ImageUrl = imageUrl, Brand = brand, Quantity = quantity });
        SaveCart(cart);
    }

    public void RemoveItem(int productId)
    {
        var cart = GetCart();
        cart.RemoveAll(x => x.ProductId == productId);
        SaveCart(cart);
    }

    public void UpdateQuantity(int productId, int quantity)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(x => x.ProductId == productId);
        if (item != null)
        {
            if (quantity <= 0) cart.Remove(item);
            else item.Quantity = quantity;
        }
        SaveCart(cart);
    }

    public void Clear() => Session.Remove(CartKey);

    public int GetCount() => GetCart().Sum(x => x.Quantity);

    public decimal GetTotal() => GetCart().Sum(x => x.LineTotal);
}
