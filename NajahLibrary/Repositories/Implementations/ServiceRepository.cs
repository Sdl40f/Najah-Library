using Microsoft.EntityFrameworkCore;
using SmartAdmin.Data;
using SmartAdmin.Domain.Entities;
using SmartAdmin.Repositories.Interfaces;

namespace SmartAdmin.Repositories.Implementations;

public class ServiceRepository(AppDbContext context)
    : Repository<Service>(context), IServiceRepository
{
    public async Task<IEnumerable<Service>> GetFeaturedServicesAsync()
        => await _dbSet.Where(s => s.IsActive && s.IsFeatured)
            .Include(s => s.Category)
            .OrderBy(s => s.SortOrder)
            .Take(8)
            .ToListAsync();

    public async Task<IEnumerable<Service>> GetByCategoryAsync(int categoryId)
        => await _dbSet.Where(s => s.IsActive && s.CategoryId == categoryId)
            .OrderBy(s => s.SortOrder)
            .ToListAsync();

    public async Task<Service?> GetWithCategoryAsync(int id)
        => await _dbSet.Include(s => s.Category)
            .Include(s => s.Reviews.Where(r => r.IsPublished))
            .ThenInclude(r => r.Client).ThenInclude(c => c.User)
            .FirstOrDefaultAsync(s => s.Id == id);

    public async Task UpdateServiceStatsAsync(int serviceId)
    {
        var service = await _dbSet.FirstOrDefaultAsync(s => s.Id == serviceId);
        if (service == null) return;
        service.TotalRequests = await _context.ServiceRequests.CountAsync(r => r.ServiceId == serviceId);
        var reviews = await _context.Reviews.Where(r => r.ServiceId == serviceId && r.IsPublished).ToListAsync();
        service.AverageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;
        service.UpdatedAt = DateTime.UtcNow;
    }
}
