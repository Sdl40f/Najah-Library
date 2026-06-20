using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartAdmin.Domain.Entities;
using SmartAdmin.Repositories.Interfaces;

namespace SmartAdmin.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("admin/services")]
public class AdminServicesController(IUnitOfWork uow) : Controller
{
    [Route("")]
    public async Task<IActionResult> Index()
    {
        return View(await uow.Services.GetAllAsync());
    }

    [Route("categories")]
    public async Task<IActionResult> Categories()
        => View(await uow.ServiceCategories.GetAllAsync());

    [Route("create"), HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Categories = await uow.ServiceCategories.GetAllAsync();
        return View(new Service());
    }

    [Route("create"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Service service)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await uow.ServiceCategories.GetAllAsync();
            return View(service);
        }
        service.CreatedAt = DateTime.UtcNow;
        await uow.Services.AddAsync(service);
        await uow.SaveChangesAsync();
        TempData["Success"] = "تم إضافة الخدمة بنجاح";
        return RedirectToAction("Index");
    }

    [Route("{id}/edit"), HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var service = await uow.Services.GetByIdAsync(id);
        if (service == null) return NotFound();
        ViewBag.Categories = await uow.ServiceCategories.GetAllAsync();
        return View(service);
    }

    [Route("{id}/edit"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Service service)
    {
        if (id != service.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await uow.ServiceCategories.GetAllAsync();
            return View(service);
        }
        service.UpdatedAt = DateTime.UtcNow;
        uow.Services.Update(service);
        await uow.SaveChangesAsync();
        TempData["Success"] = "تم تحديث الخدمة بنجاح";
        return RedirectToAction("Index");
    }

    [Route("{id}/toggle"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var service = await uow.Services.GetByIdAsync(id);
        if (service == null) return NotFound();
        service.IsActive = !service.IsActive;
        uow.Services.Update(service);
        await uow.SaveChangesAsync();
        return Json(new { success = true, isActive = service.IsActive });
    }
}
