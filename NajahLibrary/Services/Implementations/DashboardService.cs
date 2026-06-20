using Microsoft.EntityFrameworkCore;
using SmartAdmin.Data;
using SmartAdmin.Domain.Enums;
using SmartAdmin.Services.Interfaces;

namespace SmartAdmin.Services.Implementations;

public class DashboardService(AppDbContext db) : IDashboardService
{
    public async Task<DashboardKpi> GetKpisAsync()
    {
        var today = DateTime.Today;
        var monthStart = new DateTime(today.Year, today.Month, 1);

        return new DashboardKpi(
            TotalClients: await db.Clients.CountAsync(),
            TotalRequests: await db.ServiceRequests.CountAsync(),
            PendingRequests: await db.ServiceRequests.CountAsync(r =>
                r.Status == RequestStatus.New || r.Status == RequestStatus.UnderReview || r.Status == RequestStatus.InProgress),
            CompletedRequests: await db.ServiceRequests.CountAsync(r => r.Status == RequestStatus.Completed),
            TodayRequests: await db.ServiceRequests.CountAsync(r => r.CreatedAt.Date == today),
            TotalRevenue: await db.Payments.Where(p => p.Status == PaymentStatus.Paid).SumAsync(p => p.PaidAmount ?? 0),
            MonthRevenue: await db.Payments.Where(p => p.Status == PaymentStatus.Paid && p.PaidAt >= monthStart).SumAsync(p => p.PaidAmount ?? 0),
            TodayAppointments: await db.Appointments.CountAsync(a => a.AppointmentDate.Date == today)
        );
    }

    public async Task<IEnumerable<ChartDataPoint>> GetRevenueChartAsync(int months = 6)
    {
        var from = DateTime.Today.AddMonths(-months + 1);
        var payments = await db.Payments
            .Where(p => p.Status == PaymentStatus.Paid && p.PaidAt >= from)
            .ToListAsync();

        return Enumerable.Range(0, months).Select(i =>
        {
            var d = from.AddMonths(i);
            var sum = payments.Where(p => p.PaidAt!.Value.Year == d.Year && p.PaidAt.Value.Month == d.Month)
                              .Sum(p => p.PaidAmount ?? 0);
            return new ChartDataPoint($"{d:MM/yyyy}", sum);
        });
    }

    public async Task<IEnumerable<ChartDataPoint>> GetRequestsByStatusAsync()
    {
        var statuses = new[]
        {
            (RequestStatus.New, "جديد"),
            (RequestStatus.InProgress, "قيد الإنجاز"),
            (RequestStatus.Completed, "مكتمل"),
            (RequestStatus.Rejected, "مرفوض")
        };
        var result = new List<ChartDataPoint>();
        foreach (var (status, label) in statuses)
        {
            var count = await db.ServiceRequests.CountAsync(r => r.Status == status);
            result.Add(new ChartDataPoint(label, count));
        }
        return result;
    }

    public async Task<IEnumerable<ChartDataPoint>> GetTopServicesAsync(int count = 5)
        => await db.Services
            .OrderByDescending(s => s.TotalRequests)
            .Take(count)
            .Select(s => new ChartDataPoint(s.NameAr, s.TotalRequests))
            .ToListAsync();

    public async Task<IEnumerable<ChartDataPoint>> GetRequestsByMonthAsync(int months = 12)
    {
        var from = DateTime.Today.AddMonths(-months + 1);
        var requests = await db.ServiceRequests
            .Where(r => r.CreatedAt >= from)
            .ToListAsync();

        return Enumerable.Range(0, months).Select(i =>
        {
            var d = from.AddMonths(i);
            var c = requests.Count(r => r.CreatedAt.Year == d.Year && r.CreatedAt.Month == d.Month);
            return new ChartDataPoint($"{d:MM/yyyy}", c);
        });
    }
}
