using SmartAdmin.Domain.Entities;
using SmartAdmin.Domain.Enums;

namespace SmartAdmin.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalClients { get; set; }
    public int TotalRequests { get; set; }
    public int PendingRequests { get; set; }
    public int CompletedRequests { get; set; }
    public int TodayRequests { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal MonthRevenue { get; set; }
    public int TodayAppointments { get; set; }

    public IEnumerable<ServiceRequest> RecentRequests { get; set; } = [];
    public IEnumerable<Appointment> TodayAppointmentList { get; set; } = [];
    public IEnumerable<(string Label, decimal Value)> RevenueChart { get; set; } = [];
    public IEnumerable<(string Label, decimal Value)> StatusChart { get; set; } = [];
    public IEnumerable<(string Label, decimal Value)> TopServices { get; set; } = [];
}
