using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SmartAdmin.Domain.Entities;
using SmartAdmin.Domain.Enums;
using SmartAdmin.Repositories.Interfaces;
using SmartAdmin.Services.Interfaces;
using SmartAdmin.ViewModels;

namespace SmartAdmin.Controllers.Admin;

[Authorize(Roles = "Admin,Employee")]
[Route("admin/requests")]
public class AdminRequestsController(
    IUnitOfWork uow,
    IServiceRequestService requestService,
    UserManager<ApplicationUser> userManager) : Controller
{
    [Route("")]
    public async Task<IActionResult> Index(RequestStatus? status, string? q, int page = 1)
    {
        var requests = status.HasValue
            ? (await uow.ServiceRequests.GetByStatusAsync(status.Value)).ToList()
            : (await uow.ServiceRequests.GetRecentAsync(200)).ToList();

        if (!string.IsNullOrWhiteSpace(q))
            requests = requests.Where(r => r.TrackingNumber.Contains(q) || (r.Client?.User?.FullName.Contains(q) == true)).ToList();

        int pageSize = 20;
        var vm = new AdminRequestsViewModel
        {
            Requests = requests.Skip((page - 1) * pageSize).Take(pageSize),
            TotalCount = requests.Count,
            Page = page,
            FilterStatus = status,
            SearchQuery = q,
            Services = await uow.Services.GetAllAsync(),
            Employees = await uow.Employees.GetAllAsync()
        };
        return View(vm);
    }

    [Route("{id}")]
    public async Task<IActionResult> Details(int id)
    {
        var request = await uow.ServiceRequests.GetWithDetailsAsync(id);
        if (request == null) return NotFound();
        ViewBag.Employees = await uow.Employees.GetAllAsync();
        return View(request);
    }

    [HttpPost, Route("{id}/status"), ValidateAntiForgeryToken, Authorize(Roles = "Admin,Employee")]
    public async Task<IActionResult> UpdateStatus(int id, RequestStatus status, string? note)
    {
        var user = await userManager.GetUserAsync(User);
        await requestService.UpdateStatusAsync(id, status, user!.Id, note);
        TempData["Success"] = "تم تحديث حالة الطلب بنجاح";
        return RedirectToAction("Details", new { id });
    }

    [HttpPost, Route("{id}/assign"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> AssignEmployee(int id, int employeeId)
    {
        await requestService.AssignEmployeeAsync(id, employeeId);
        TempData["Success"] = "تم تعيين الموظف بنجاح";
        return RedirectToAction("Details", new { id });
    }
}
