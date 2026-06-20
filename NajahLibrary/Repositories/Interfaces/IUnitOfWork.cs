using SmartAdmin.Domain.Entities;

namespace SmartAdmin.Repositories.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IServiceCategoryRepository ServiceCategories { get; }
    IServiceRepository Services { get; }
    IServiceRequestRepository ServiceRequests { get; }
    IAppointmentRepository Appointments { get; }
    IRepository<Client> Clients { get; }
    IRepository<Employee> Employees { get; }
    IRepository<Payment> Payments { get; }
    IRepository<Review> Reviews { get; }
    IRepository<Article> Articles { get; }
    IRepository<ArticleCategory> ArticleCategories { get; }
    IRepository<Notification> Notifications { get; }
    IRepository<AuditLog> AuditLogs { get; }
    IRepository<ProductCategory> ProductCategories { get; }
    IRepository<Product> Products { get; }

    Task<int> SaveChangesAsync();
}
