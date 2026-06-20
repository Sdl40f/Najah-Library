using System.ComponentModel.DataAnnotations.Schema;

namespace SmartAdmin.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string NameFr { get; set; } = string.Empty;
    public string? DescriptionAr { get; set; }
    public string? DescriptionFr { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountedPrice { get; set; }
    public int StockQuantity { get; set; }
    public string? ImageUrl { get; set; }
    public string? Brand { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; }
    public int SortOrder { get; set; }
    public int TotalSales { get; set; }
    public double AverageRating { get; set; } = 4.5;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [NotMapped] public decimal EffectivePrice => DiscountedPrice ?? Price;
    [NotMapped] public bool HasDiscount => DiscountedPrice.HasValue && DiscountedPrice < Price;
    [NotMapped] public int DiscountPercent => HasDiscount ? (int)((1 - DiscountedPrice!.Value / Price) * 100) : 0;

    public ProductCategory Category { get; set; } = null!;
}
