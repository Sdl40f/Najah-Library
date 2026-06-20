using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SmartAdmin.Domain.Entities;
using SmartAdmin.Repositories.Interfaces;
using SmartAdmin.Services.Interfaces;
using SmartAdmin.ViewModels;

namespace SmartAdmin.Controllers;

[Authorize]
public class AppointmentsController(
    IUnitOfWork uow,
    IAppointmentService appointmentService,
    UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Book(int? serviceId)
    {
        var services = (await uow.Services.FindAsync(s => s.IsActive && s.AllowAppointment)).ToList();
        var slots = serviceId.HasValue
            ? (await appointmentService.GetAvailableSlotsAsync(DateTime.Today.AddDays(1), serviceId.Value)).ToList()
            : new List<TimeSpan>();

        return View(new BookAppointmentViewModel
        {
            ServiceId = serviceId ?? 0,
            AvailableServices = services,
            AvailableSlots = slots
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetSlots(int serviceId, DateTime date)
    {
        var slots = await appointmentService.GetAvailableSlotsAsync(date, serviceId);
        return Json(slots.Select(s => s.ToString(@"hh\:mm")));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(BookAppointmentViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = await userManager.GetUserAsync(User);
        var client = await uow.Clients.FirstOrDefaultAsync(c => c.UserId == user!.Id);
        if (client == null) return BadRequest();

        try
        {
            var appointment = await appointmentService.BookAsync(client.Id, vm.ServiceId, vm.AppointmentDate, vm.AppointmentTime, vm.Notes);
            TempData["Success"] = $"تم حجز موعدك بنجاح! رقم الموعد: {appointment.Id}";
            return RedirectToAction("MyAppointments");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(vm);
        }
    }

    [Route("appointments/my-appointments")]
    public async Task<IActionResult> MyAppointments()
    {
        var user = await userManager.GetUserAsync(User);
        var client = await uow.Clients.FirstOrDefaultAsync(c => c.UserId == user!.Id);
        if (client == null) return View(new List<Appointment>());

        var appointments = await uow.Appointments.GetByClientAsync(client.Id);
        return View(appointments);
    }
}
