using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using SmartAdmin.Domain.Entities;
using SmartAdmin.Domain.Enums;

namespace SmartAdmin.ViewModels;

public class NewRequestViewModel
{
    public Service Service { get; set; } = null!;

    [MaxLength(2000)]
    public string? Notes { get; set; }

    public List<IFormFile>? Files { get; set; }
}

public class TrackRequestViewModel
{
    public string? TrackingNumber { get; set; }
    public ServiceRequest? Request { get; set; }
    public bool Searched { get; set; }
}

public class RequestHistoryViewModel
{
    public IEnumerable<ServiceRequest> Requests { get; set; } = [];
    public int TotalCount { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public RequestStatus? FilterStatus { get; set; }
}

public class EditRequestViewModel
{
    public int Id { get; set; }
    public string TrackingNumber { get; set; } = string.Empty;
    public Service Service { get; set; } = null!;
    public List<ServiceRequestFile> ExistingFiles { get; set; } = new();

    [MaxLength(2000)]
    public string? Notes { get; set; }

    public List<IFormFile>? NewFiles { get; set; }
    public List<int> RemoveFileIds { get; set; } = new();
}

public class AdminRequestsViewModel
{
    public IEnumerable<ServiceRequest> Requests { get; set; } = [];
    public int TotalCount { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public RequestStatus? FilterStatus { get; set; }
    public string? SearchQuery { get; set; }
    public int? FilterServiceId { get; set; }
    public IEnumerable<Service> Services { get; set; } = [];
    public IEnumerable<Employee> Employees { get; set; } = [];
}
