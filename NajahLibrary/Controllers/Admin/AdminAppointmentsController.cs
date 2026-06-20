using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartAdmin.Domain.Enums;
using SmartAdmin.Repositories.Interfaces;
using SmartAdmin.Services.Interfaces;
using SmartAdmin.ViewModels;

namespace SmartAdmin.Controllers.Admin;

[Authorize(Roles = "Admin,Employee")]
[Route("admin/appointments")]
public class AdminAppointmentsController(IUnitOfWork uow, IAppointmentService appointmentService) : Controller
{
    [Route("")]
    public async Task<IActionResult> Index(DateTime? date)
    {
        var selectedDate = date ?? DateTime.Today;
        var appointments = await uow.Appointments.GetByDateAsync(selectedDate);
        return View(new AppointmentListViewModel { Appointments = appointments, SelectedDate = selectedDate });
    }

    [HttpPost, Route("{id}/confirm"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(int id, int? employeeId)
    {
        await appointmentService.ConfirmAsync(id, employeeId);
        TempData["Success"] = "تم تأكيد الموعد";
        return RedirectToAction("Index");
    }

    [HttpPost, Route("{id}/cancel"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string reason)
    {
        await appointmentService.CancelAsync(id, reason);
        TempData["Success"] = "تم إلغاء الموعد";
        return RedirectToAction("Index");
    }
}
