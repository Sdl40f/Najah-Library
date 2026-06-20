using SmartAdmin.Domain.Entities;

namespace SmartAdmin.Repositories.Interfaces;

public interface IAppointmentRepository : IRepository<Appointment>
{
    Task<IEnumerable<Appointment>> GetByClientAsync(int clientId);
    Task<IEnumerable<Appointment>> GetByDateAsync(DateTime date);
    Task<IEnumerable<TimeSpan>> GetBookedTimeSlotsAsync(DateTime date, int serviceId);
}
