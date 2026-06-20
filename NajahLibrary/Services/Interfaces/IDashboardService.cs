namespace SmartAdmin.Services.Interfaces;

public record DashboardKpi(
    int TotalClients,
    int TotalRequests,
    int PendingRequests,
    int CompletedRequests,
    int TodayRequests,
    decimal TotalRevenue,
    decimal MonthRevenue,
    int TodayAppointments
);

public record ChartDataPoint(string Label, decimal Value);

public interface IDashboardService
{
    Task<DashboardKpi> GetKpisAsync();
    Task<IEnumerable<ChartDataPoint>> GetRevenueChartAsync(int months = 6);
    Task<IEnumerable<ChartDataPoint>> GetRequestsByStatusAsync();
    Task<IEnumerable<ChartDataPoint>> GetTopServicesAsync(int count = 5);
    Task<IEnumerable<ChartDataPoint>> GetRequestsByMonthAsync(int months = 12);
}
