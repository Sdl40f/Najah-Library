using SmartAdmin.Domain.Entities;
using SmartAdmin.Services.Interfaces;

namespace SmartAdmin.ViewModels;

public class HomeIndexViewModel
{
    public IEnumerable<Service> FeaturedServices { get; set; } = [];
    public IEnumerable<ServiceCategory> Categories { get; set; } = [];
    public IEnumerable<Article> FeaturedArticles { get; set; } = [];
    public DashboardKpi? Kpi { get; set; }
}
