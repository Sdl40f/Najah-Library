using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartAdmin.Domain.Enums;
using SmartAdmin.Repositories.Interfaces;
using SmartAdmin.Services.Interfaces;
using SmartAdmin.ViewModels;

namespace SmartAdmin.Controllers.Admin;

[Authorize(Roles = "Admin,Employee")]
[Route("admin")]
public class AdminDashboardController(IDashboardService dashboard, IUnitOfWork uow) : Controller
{
    [Route(""), Route("dashboard")]
    public async Task<IActionResult> Index()
    {
        var kpi = await dashboard.GetKpisAsync();
        var revenue = await dashboard.GetRevenueChartAsync(6);
        var statusChart = await dashboard.GetRequestsByStatusAsync();
        var topServices = await dashboard.GetTopServicesAsync(5);
        var today = DateTime.Today;

        var vm = new AdminDashboardViewModel
        {
            TotalClients = kpi.TotalClients,
            TotalRequests = kpi.TotalRequests,
            PendingRequests = kpi.PendingRequests,
            CompletedRequests = kpi.CompletedRequests,
            TodayRequests = kpi.TodayRequests,
            TotalRevenue = kpi.TotalRevenue,
            MonthRevenue = kpi.MonthRevenue,
            TodayAppointments = kpi.TodayAppointments,
            RecentRequests = await uow.ServiceRequests.GetRecentAsync(10),
            TodayAppointmentList = await uow.Appointments.GetByDateAsync(today),
            RevenueChart = revenue.Select(d => (d.Label, d.Value)),
            StatusChart = statusChart.Select(d => (d.Label, d.Value)),
            TopServices = topServices.Select(d => (d.Label, d.Value))
        };
        return View(vm);
    }

    [HttpGet, Route("api/kpis")]
    public async Task<IActionResult> ApiKpis()
    {
        var kpi = await dashboard.GetKpisAsync();
        return Json(kpi);
    }

    [HttpGet, Route("api/revenue")]
    public async Task<IActionResult> ApiRevenue(int months = 6)
        => Json(await dashboard.GetRevenueChartAsync(months));

    [HttpGet, Route("api/requests-by-month")]
    public async Task<IActionResult> ApiRequestsByMonth(int months = 12)
        => Json(await dashboard.GetRequestsByMonthAsync(months));
}
