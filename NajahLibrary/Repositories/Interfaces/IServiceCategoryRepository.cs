using SmartAdmin.Domain.Entities;

namespace SmartAdmin.Repositories.Interfaces;

public interface IServiceCategoryRepository : IRepository<ServiceCategory>
{
    Task<IEnumerable<ServiceCategory>> GetActiveCategoriesWithServicesAsync();
}
