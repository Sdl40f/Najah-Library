using Microsoft.EntityFrameworkCore;
using SmartAdmin.Data;
using SmartAdmin.Domain.Entities;
using SmartAdmin.Repositories.Interfaces;

namespace SmartAdmin.Repositories.Implementations;

public class ServiceCategoryRepository(AppDbContext context)
    : Repository<ServiceCategory>(context), IServiceCategoryRepository
{
    public async Task<IEnumerable<ServiceCategory>> GetActiveCategoriesWithServicesAsync()
        => await _dbSet
            .Where(c => c.IsActive)
            .Include(c => c.Services.Where(s => s.IsActive))
            .OrderBy(c => c.SortOrder)
            .ToListAsync();
}
