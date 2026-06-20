using SmartAdmin.Domain.Entities;
using SmartAdmin.Domain.Enums;
using SmartAdmin.Repositories.Interfaces;
using SmartAdmin.Services.Interfaces;


namespace SmartAdmin.Services.Implementations;

public class AppointmentService(IUnitOfWork uow) : IAppointmentService
{
    private static readonly TimeSpan WorkStart = new(9, 0, 0);
    private static readonly TimeSpan WorkEnd = new(17, 0, 0);
    private static readonly TimeSpan SlotDuration = new(0, 30, 0);

    public async Task<Appointment> BookAsync(int clientId, int serviceId, DateTime date, TimeSpan time, string? notes)
    {
        var booked = await uow.Appointments.GetBookedTimeSlotsAsync(date, serviceId);
        if (booked.Contains(time))
            throw new InvalidOperationException("هذا الموعد محجوز بالفعل");

        var appointment = new Appointment
        {
            ClientId = clientId,
            ServiceId = serviceId,
            AppointmentDate = date,
            AppointmentTime = time,
            ClientNotes = notes,
            Status = AppointmentStatus.Pending
        };

        await uow.Appointments.AddAsync(appointment);
        await uow.SaveChangesAsync();
        return appointment;
    }

    public async Task<IEnumerable<TimeSpan>> GetAvailableSlotsAsync(DateTime date, int serviceId)
    {
        var booked = await uow.Appointments.GetBookedTimeSlotsAsync(date, serviceId);
        var slots = new List<TimeSpan>();
        var current = WorkStart;
        while (current < WorkEnd)
        {
            if (!booked.Contains(current))
                slots.Add(current);
            current = current.Add(SlotDuration);
        }
        return slots;
    }

    public async Task ConfirmAsync(int appointmentId, int? employeeId = null)
    {
        var appointment = await uow.Appointments.GetByIdAsync(appointmentId)
            ?? throw new InvalidOperationException("الموعد غير موجود");

        appointment.Status = AppointmentStatus.Confirmed;
        appointment.ConfirmedAt = DateTime.UtcNow;
        if (employeeId.HasValue) appointment.EmployeeId = employeeId;

        uow.Appointments.Update(appointment);
        await uow.SaveChangesAsync();
    }

    public async Task CancelAsync(int appointmentId, string reason)
    {
        var appointment = await uow.Appointments.GetByIdAsync(appointmentId)
            ?? throw new InvalidOperationException("الموعد غير موجود");

        appointment.Status = AppointmentStatus.Cancelled;
        appointment.AdminNotes = reason;
        uow.Appointments.Update(appointment);
        await uow.SaveChangesAsync();
    }
}
