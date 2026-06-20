using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartAdmin.Repositories.Interfaces;
using SmartAdmin.Services.Interfaces;

namespace SmartAdmin.Controllers;

[Route("cart")]
public class CartController(ICartService cart, IUnitOfWork uow) : Controller
{
    [Route("")]
    public IActionResult Index()
    {
        ViewData["Title"] = "سلة التسوق";
        return View(cart.GetCart());
    }

    [Route("add"), HttpPost]
    public async Task<IActionResult> Add(int productId, int quantity = 1)
    {
        var product = await uow.Products.Query()
            .FirstOrDefaultAsync(p => p.Id == productId && p.IsActive);

        if (product == null)
            return Json(new { success = false, message = "المنتج غير موجود" });

        var price = product.DiscountedPrice ?? product.Price;
        cart.AddItem(product.Id, product.NameAr, product.NameFr, price, product.ImageUrl, product.Brand, quantity);

        return Json(new { success = true, count = cart.GetCount(), message = "تمت الإضافة إلى السلة ✓" });
    }

    [Route("remove/{productId:int}"), HttpPost]
    public IActionResult Remove(int productId)
    {
        cart.RemoveItem(productId);
        return Json(new { success = true });
    }

    [Route("update"), HttpPost]
    public IActionResult Update(int productId, int quantity)
    {
        cart.UpdateQuantity(productId, quantity);
        return Json(new
        {
            success = true,
            count = cart.GetCount(),
            total = cart.GetTotal().ToString("0.00"),
            lineTotal = (cart.GetCart().FirstOrDefault(x => x.ProductId == productId)?.LineTotal ?? 0).ToString("0.00")
        });
    }

    [Route("clear"), HttpPost]
    public IActionResult Clear()
    {
        cart.Clear();
        TempData["Success"] = "تم إفراغ السلة";
        return RedirectToAction("Index");
    }

    [Route("count")]
    public IActionResult Count() => Json(new { count = cart.GetCount() });
}
