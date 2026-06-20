using Microsoft.EntityFrameworkCore;
using SmartAdmin.Data;
using SmartAdmin.Domain.Entities;
using SmartAdmin.Repositories.Interfaces;

namespace SmartAdmin.Repositories.Implementations;

public class AppointmentRepository(AppDbContext context)
    : Repository<Appointment>(context), IAppointmentRepository
{
    public async Task<IEnumerable<Appointment>> GetByClientAsync(int clientId)
        => await _dbSet.Where(a => a.ClientId == clientId)
            .Include(a => a.Service)
            .OrderByDescending(a => a.AppointmentDate)
            .ToListAsync();

    public async Task<IEnumerable<Appointment>> GetByDateAsync(DateTime date)
        => await _dbSet.Where(a => a.AppointmentDate.Date == date.Date)
            .Include(a => a.Client).ThenInclude(c => c.User)
            .Include(a => a.Service)
            .Include(a => a.Employee).ThenInclude(e => e!.User)
            .OrderBy(a => a.AppointmentTime)
            .ToListAsync();

    public async Task<IEnumerable<TimeSpan>> GetBookedTimeSlotsAsync(DateTime date, int serviceId)
        => await _dbSet
            .Where(a => a.AppointmentDate.Date == date.Date && a.ServiceId == serviceId)
            .Select(a => a.AppointmentTime)
            .ToListAsync();
}
