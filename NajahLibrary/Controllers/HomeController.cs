using Microsoft.AspNetCore.Mvc;
using SmartAdmin.Repositories.Interfaces;
using SmartAdmin.Services.Interfaces;
using SmartAdmin.ViewModels;

namespace SmartAdmin.Controllers;

public class HomeController(IUnitOfWork uow, IDashboardService dashboard) : Controller
{
    public async Task<IActionResult> Index()
    {
        var vm = new HomeIndexViewModel
        {
            FeaturedServices = (await uow.Services.GetFeaturedServicesAsync()).ToList(),
            Categories = (await uow.ServiceCategories.GetActiveCategoriesWithServicesAsync()).ToList(),
            FeaturedArticles = (await uow.Articles.FindAsync(a => a.IsPublished && a.IsFeatured)).OrderByDescending(a => a.PublishedAt).Take(3).ToList(),
            Kpi = await dashboard.GetKpisAsync()
        };
        return View(vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
