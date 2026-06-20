using Microsoft.AspNetCore.Mvc;
using SmartAdmin.Repositories.Interfaces;
using SmartAdmin.ViewModels;

namespace SmartAdmin.Controllers;

public class ServicesController(IUnitOfWork uow) : Controller
{
    public async Task<IActionResult> Index(int? categoryId, string? q)
    {
        var categories = (await uow.ServiceCategories.GetActiveCategoriesWithServicesAsync()).ToList();
        var services = categoryId.HasValue
            ? (await uow.Services.GetByCategoryAsync(categoryId.Value)).ToList()
            : (await uow.Services.FindAsync(s => s.IsActive)).OrderBy(s => s.SortOrder).ToList();

        if (!string.IsNullOrWhiteSpace(q))
            services = services.Where(s => s.NameAr.Contains(q) || s.NameFr.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();

        var vm = new ServicesIndexViewModel
        {
            Categories = categories,
            Services = services,
            FeaturedServices = await uow.Services.GetFeaturedServicesAsync(),
            SelectedCategoryId = categoryId,
            SearchQuery = q,
            TotalCount = services.Count
        };
        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var service = await uow.Services.GetWithCategoryAsync(id);
        if (service == null) return NotFound();

        service.TotalRequests++;
        uow.Services.Update(service);
        await uow.SaveChangesAsync();

        var related = await uow.Services.GetByCategoryAsync(service.CategoryId);
        var vm = new ServiceDetailsViewModel
        {
            Service = service,
            RelatedServices = related.Where(s => s.Id != id).Take(4),
            CanRequest = service.AllowOnlineRequest,
            CanBook = service.AllowAppointment
        };
        return View(vm);
    }
}
