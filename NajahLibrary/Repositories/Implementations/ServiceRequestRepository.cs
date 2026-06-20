using Microsoft.EntityFrameworkCore;
using SmartAdmin.Data;
using SmartAdmin.Domain.Entities;
using SmartAdmin.Domain.Enums;
using SmartAdmin.Repositories.Interfaces;

namespace SmartAdmin.Repositories.Implementations;

public class ServiceRequestRepository(AppDbContext context)
    : Repository<ServiceRequest>(context), IServiceRequestRepository
{
    public async Task<ServiceRequest?> GetByTrackingNumberAsync(string trackingNumber)
        => await _dbSet.Include(r => r.Service).ThenInclude(s => s.Category)
            .Include(r => r.Client).ThenInclude(c => c.User)
            .Include(r => r.StatusHistory)
            .Include(r => r.Payment)
            .FirstOrDefaultAsync(r => r.TrackingNumber == trackingNumber);

    public async Task<ServiceRequest?> GetWithDetailsAsync(int id)
        => await _dbSet.Include(r => r.Service).ThenInclude(s => s.Category)
            .Include(r => r.Client).ThenInclude(c => c.User)
            .Include(r => r.AssignedEmployee).ThenInclude(e => e!.User)
            .Include(r => r.Files)
            .Include(r => r.StatusHistory)
            .Include(r => r.Payment)
            .Include(r => r.Review)
            .FirstOrDefaultAsync(r => r.Id == id);

    public async Task<IEnumerable<ServiceRequest>> GetByClientAsync(int clientId)
        => await _dbSet.Where(r => r.ClientId == clientId)
            .Include(r => r.Service).ThenInclude(s => s.Category)
            .Include(r => r.Payment)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<ServiceRequest>> GetByStatusAsync(RequestStatus status)
        => await _dbSet.Where(r => r.Status == status)
            .Include(r => r.Service)
            .Include(r => r.Client).ThenInclude(c => c.User)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<ServiceRequest>> GetRecentAsync(int count = 10)
        => await _dbSet.Include(r => r.Service)
            .Include(r => r.Client).ThenInclude(c => c.User)
            .OrderByDescending(r => r.CreatedAt)
            .Take(count)
            .ToListAsync();

    public async Task<int> GetCountByStatusAsync(RequestStatus status)
        => await _dbSet.CountAsync(r => r.Status == status);

    public async Task<decimal> GetTotalRevenueAsync(DateTime? from = null, DateTime? to = null)
    {
        var q = _context.Payments.Where(p => p.Status == PaymentStatus.Paid);
        if (from.HasValue) q = q.Where(p => p.PaidAt >= from);
        if (to.HasValue) q = q.Where(p => p.PaidAt <= to);
        return await q.SumAsync(p => p.PaidAmount ?? 0);
    }

    public string GenerateTrackingNumber()
        => $"SA{DateTime.Now.Year}{DateTime.Now.Month:D2}{new Random().Next(1000, 9999)}";
}
