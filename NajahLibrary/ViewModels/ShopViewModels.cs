using SmartAdmin.Domain.Entities;

namespace SmartAdmin.ViewModels;

public class ShopIndexViewModel
{
    public List<Product> Products { get; set; } = new();
    public List<ProductCategory> Categories { get; set; } = new();
    public int? SelectedCategoryId { get; set; }
    public string? SearchTerm { get; set; }
    public string? SortBy { get; set; }
    public int TotalCount { get; set; }
}

public class ProductDetailViewModel
{
    public Product Product { get; set; } = null!;
    public List<Product> RelatedProducts { get; set; } = new();
}
