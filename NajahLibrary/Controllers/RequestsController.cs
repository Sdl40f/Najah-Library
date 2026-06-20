using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SmartAdmin.Domain.Entities;
using SmartAdmin.Domain.Enums;
using SmartAdmin.Repositories.Interfaces;
using SmartAdmin.Services.Interfaces;
using SmartAdmin.ViewModels;

namespace SmartAdmin.Controllers;

[Authorize]
public class RequestsController(
    IUnitOfWork uow,
    IServiceRequestService requestService,
    UserManager<ApplicationUser> userManager,
    IWebHostEnvironment env) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Track(string? trackingNumber)
    {
        var vm = new TrackRequestViewModel { TrackingNumber = trackingNumber, Searched = !string.IsNullOrEmpty(trackingNumber) };
        if (!string.IsNullOrEmpty(trackingNumber))
            vm.Request = await uow.ServiceRequests.GetByTrackingNumberAsync(trackingNumber);
        return View(vm);
    }

    public async Task<IActionResult> History(int page = 1, RequestStatus? status = null)
    {
        var user = await userManager.GetUserAsync(User);
        var client = await uow.Clients.FirstOrDefaultAsync(c => c.UserId == user!.Id);
        if (client == null) return RedirectToAction("Index", "Home");

        var requests = await uow.ServiceRequests.GetByClientAsync(client.Id);
        if (status.HasValue) requests = requests.Where(r => r.Status == status);

        var vm = new RequestHistoryViewModel
        {
            Requests = requests.Skip((page - 1) * 10).Take(10),
            TotalCount = requests.Count(),
            Page = page,
            FilterStatus = status
        };
        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> New(int serviceId)
    {
        var service = await uow.Services.GetWithCategoryAsync(serviceId);
        if (service == null || !service.AllowOnlineRequest) return NotFound();

        return View(new NewRequestViewModel { Service = service });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> New(int serviceId, string? notes, List<IFormFile>? files)
    {
        var user = await userManager.GetUserAsync(User);
        var client = await uow.Clients.FirstOrDefaultAsync(c => c.UserId == user!.Id);
        if (client == null) return BadRequest();

        try
        {
            var uploadsPath = Path.Combine(env.WebRootPath, "uploads", "requests");
            var request = await requestService.CreateRequestAsync(serviceId, client.Id, notes, files, uploadsPath);
            TempData["Success"] = $"تم إرسال طلبك بنجاح! رقم التتبع: {request.TrackingNumber}";
            return RedirectToAction("Track", new { trackingNumber = request.TrackingNumber });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            var service = await uow.Services.GetWithCategoryAsync(serviceId);
            return View(new NewRequestViewModel { Service = service! });
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        var request = await uow.ServiceRequests.GetWithDetailsAsync(id);
        if (request == null) return NotFound();

        var user = await userManager.GetUserAsync(User);
        var client = await uow.Clients.FirstOrDefaultAsync(c => c.UserId == user!.Id);

        if (!User.IsInRole(Roles.Admin) && !User.IsInRole(Roles.Employee) && request.ClientId != client?.Id)
            return Forbid();

        return View(request);
    }

    // ── Edit ───────────────────────────────────────────────────────────
    private static readonly RequestStatus[] EditableStatuses =
        [RequestStatus.New, RequestStatus.Pending];

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var request = await uow.ServiceRequests.GetWithDetailsAsync(id);
        if (request == null) return NotFound();

        var user   = await userManager.GetUserAsync(User);
        var client = await uow.Clients.FirstOrDefaultAsync(c => c.UserId == user!.Id);
        if (request.ClientId != client?.Id) return Forbid();
        if (!EditableStatuses.Contains(request.Status))
        {
            TempData["Error"] = "لا يمكن تعديل الطلب في حالته الحالية.";
            return RedirectToAction("Details", new { id });
        }

        return View(new EditRequestViewModel
        {
            Id = request.Id,
            TrackingNumber = request.TrackingNumber,
            Service = request.Service,
            Notes = request.ClientNotes,
            ExistingFiles = request.Files.ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditRequestViewModel vm)
    {
        var request = await uow.ServiceRequests.GetWithDetailsAsync(id);
        if (request == null) return NotFound();

        var user   = await userManager.GetUserAsync(User);
        var client = await uow.Clients.FirstOrDefaultAsync(c => c.UserId == user!.Id);
        if (request.ClientId != client?.Id) return Forbid();
        if (!EditableStatuses.Contains(request.Status))
        {
            TempData["Error"] = "لا يمكن تعديل الطلب في حالته الحالية.";
            return RedirectToAction("Details", new { id });
        }

        try
        {
            var uploadsPath = Path.Combine(env.WebRootPath, "uploads", "requests");

            // Remove selected files
            if (vm.RemoveFileIds?.Any() == true)
            {
                foreach (var fid in vm.RemoveFileIds)
                {
                    var f = request.Files.FirstOrDefault(x => x.Id == fid);
                    if (f != null)
                    {
                        var fullPath = Path.Combine(uploadsPath, f.FileName);
                        if (System.IO.File.Exists(fullPath))
                            System.IO.File.Delete(fullPath);
                        request.Files.Remove(f);
                    }
                }
            }

            // Add new files
            if (vm.NewFiles?.Any(f => f.Length > 0) == true)
            {
                foreach (var file in vm.NewFiles.Where(f => f.Length > 0))
                {
                    var filePath = await requestService.UploadFileAsync(file, uploadsPath);
                    request.Files.Add(new ServiceRequestFile
                    {
                        RequestId = request.Id,
                        FileName = Path.GetFileName(filePath),
                        OriginalFileName = file.FileName,
                        FilePath = filePath,
                        ContentType = file.ContentType,
                        FileSizeBytes = file.Length
                    });
                }
            }

            request.ClientNotes = vm.Notes;
            request.UpdatedAt   = DateTime.UtcNow;
            uow.ServiceRequests.Update(request);
            await uow.SaveChangesAsync();

            TempData["Success"] = "تم تحديث الطلب بنجاح.";
            return RedirectToAction("Details", new { id });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            vm.Service       = request.Service;
            vm.ExistingFiles = request.Files.ToList();
            return View(vm);
        }
    }

    // ── Cancel ─────────────────────────────────────────────────────────
    private static readonly RequestStatus[] CancellableStatuses =
        [RequestStatus.New, RequestStatus.UnderReview, RequestStatus.Pending];

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string? reason)
    {
        var request = await uow.ServiceRequests.GetWithDetailsAsync(id);
        if (request == null) return NotFound();

        var user   = await userManager.GetUserAsync(User);
        var client = await uow.Clients.FirstOrDefaultAsync(c => c.UserId == user!.Id);
        if (request.ClientId != client?.Id) return Forbid();

        if (!CancellableStatuses.Contains(request.Status))
        {
            TempData["Error"] = "لا يمكن إلغاء الطلب في حالته الحالية.";
            return RedirectToAction("Details", new { id });
        }

        await requestService.UpdateStatusAsync(request.Id, RequestStatus.Cancelled, user!.Id,
            string.IsNullOrWhiteSpace(reason) ? "إلغاء من قِبَل العميل" : reason);

        TempData["Success"] = "تم إلغاء الطلب بنجاح.";
        return RedirectToAction("History");
    }
}
