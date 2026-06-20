using SmartAdmin.Domain.Entities;

namespace SmartAdmin.Repositories.Interfaces;

public interface IServiceRepository : IRepository<Service>
{
    Task<IEnumerable<Service>> GetFeaturedServicesAsync();
    Task<IEnumerable<Service>> GetByCategoryAsync(int categoryId);
    Task<Service?> GetWithCategoryAsync(int id);
    Task UpdateServiceStatsAsync(int serviceId);
}
