using SmartAdmin.Domain.Entities;
using SmartAdmin.Domain.Enums;

namespace SmartAdmin.Repositories.Interfaces;

public interface IServiceRequestRepository : IRepository<ServiceRequest>
{
    Task<ServiceRequest?> GetByTrackingNumberAsync(string trackingNumber);
    Task<ServiceRequest?> GetWithDetailsAsync(int id);
    Task<IEnumerable<ServiceRequest>> GetByClientAsync(int clientId);
    Task<IEnumerable<ServiceRequest>> GetByStatusAsync(RequestStatus status);
    Task<IEnumerable<ServiceRequest>> GetRecentAsync(int count = 10);
    Task<int> GetCountByStatusAsync(RequestStatus status);
    Task<decimal> GetTotalRevenueAsync(DateTime? from = null, DateTime? to = null);
    string GenerateTrackingNumber();
}
