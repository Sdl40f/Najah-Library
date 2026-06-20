using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartAdmin.Repositories.Interfaces;
using SmartAdmin.ViewModels;

namespace SmartAdmin.Controllers;

[Route("shop")]
public class ShopController(IUnitOfWork uow) : Controller
{
    [Route("")]
    public async Task<IActionResult> Index(int? categoryId, string? search, string? sort)
    {
        var categories = await uow.ProductCategories.Query()
            .Where(c => c.IsActive)
            .OrderBy(c => c.SortOrder)
            .ToListAsync();

        var query = uow.Products.Query()
            .Include(p => p.Category)
            .Where(p => p.IsActive);

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.NameAr.Contains(search) || p.NameFr.Contains(search));

        // Use mapped columns only in OrderBy — no computed/NotMapped props
        query = sort switch
        {
            "price_asc"  => query.OrderBy(p => p.DiscountedPrice ?? p.Price),
            "price_desc" => query.OrderByDescending(p => p.DiscountedPrice ?? p.Price),
            "popular"    => query.OrderByDescending(p => p.TotalSales),
            "rating"     => query.OrderByDescending(p => p.AverageRating),
            _            => query.OrderByDescending(p => p.IsFeatured).ThenBy(p => p.SortOrder)
        };

        var products = await query.ToListAsync();

        return View(new ShopIndexViewModel
        {
            Products = products,
            Categories = categories,
            SelectedCategoryId = categoryId,
            SearchTerm = search,
            SortBy = sort,
            TotalCount = products.Count
        });
    }

    [Route("{id:int}")]
    public async Task<IActionResult> Detail(int id)
    {
        var product = await uow.Products.Query()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null) return NotFound();

        var related = await uow.Products.Query()
            .Include(p => p.Category)
            .Where(p => p.CategoryId == product.CategoryId && p.Id != id && p.IsActive)
            .OrderBy(p => p.SortOrder)
            .Take(4)
            .ToListAsync();

        ViewData["Title"] = product.NameAr;
        return View(new ProductDetailViewModel { Product = product, RelatedProducts = related });
    }
}
