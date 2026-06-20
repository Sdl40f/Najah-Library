using SmartAdmin.Data;
using SmartAdmin.Domain.Entities;
using SmartAdmin.Repositories.Interfaces;

namespace SmartAdmin.Repositories.Implementations;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IServiceCategoryRepository ServiceCategories { get; }
    public IServiceRepository Services { get; }
    public IServiceRequestRepository ServiceRequests { get; }
    public IAppointmentRepository Appointments { get; }
    public IRepository<Client> Clients { get; }
    public IRepository<Employee> Employees { get; }
    public IRepository<Payment> Payments { get; }
    public IRepository<Review> Reviews { get; }
    public IRepository<Article> Articles { get; }
    public IRepository<ArticleCategory> ArticleCategories { get; }
    public IRepository<Notification> Notifications { get; }
    public IRepository<AuditLog> AuditLogs { get; }
    public IRepository<ProductCategory> ProductCategories { get; }
    public IRepository<Product> Products { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        ServiceCategories = new ServiceCategoryRepository(context);
        Services = new ServiceRepository(context);
        ServiceRequests = new ServiceRequestRepository(context);
        Appointments = new AppointmentRepository(context);
        Clients = new Repository<Client>(context);
        Employees = new Repository<Employee>(context);
        Payments = new Repository<Payment>(context);
        Reviews = new Repository<Review>(context);
        Articles = new Repository<Article>(context);
        ArticleCategories = new Repository<ArticleCategory>(context);
        Notifications = new Repository<Notification>(context);
        AuditLogs = new Repository<AuditLog>(context);
        ProductCategories = new Repository<ProductCategory>(context);
        Products = new Repository<Product>(context);
    }

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
    public void Dispose() => _context.Dispose();
}
