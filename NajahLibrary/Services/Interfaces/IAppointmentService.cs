using SmartAdmin.Domain.Entities;

namespace SmartAdmin.Services.Interfaces;

public interface IAppointmentService
{
    Task<Appointment> BookAsync(int clientId, int serviceId, DateTime date, TimeSpan time, string? notes);
    Task<IEnumerable<TimeSpan>> GetAvailableSlotsAsync(DateTime date, int serviceId);
    Task ConfirmAsync(int appointmentId, int? employeeId = null);
    Task CancelAsync(int appointmentId, string reason);
}
