using SmartAdmin.Domain.Entities;

namespace SmartAdmin.ViewModels;

public class ServicesIndexViewModel
{
    public IEnumerable<ServiceCategory> Categories { get; set; } = [];
    public IEnumerable<Service> Services { get; set; } = [];
    public IEnumerable<Service> FeaturedServices { get; set; } = [];
    public int? SelectedCategoryId { get; set; }
    public string? SearchQuery { get; set; }
    public int TotalCount { get; set; }
}

public class ServiceDetailsViewModel
{
    public Service Service { get; set; } = null!;
    public IEnumerable<Service> RelatedServices { get; set; } = [];
    public bool CanRequest { get; set; }
    public bool CanBook { get; set; }
}
