using SmartAdmin.Domain.Models;

namespace SmartAdmin.Services.Interfaces;

public interface ICartService
{
    List<CartItem> GetCart();
    void AddItem(int productId, string nameAr, string nameFr, decimal price, string? imageUrl, string? brand, int quantity = 1);
    void RemoveItem(int productId);
    void UpdateQuantity(int productId, int quantity);
    void Clear();
    int GetCount();
    decimal GetTotal();
}
