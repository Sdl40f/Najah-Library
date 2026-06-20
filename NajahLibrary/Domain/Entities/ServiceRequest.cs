using SmartAdmin.Domain.Enums;

namespace SmartAdmin.Domain.Entities;

public class ServiceRequest
{
    public int Id { get; set; }
    public string TrackingNumber { get; set; } = string.Empty;
    public int ServiceId { get; set; }
    public int ClientId { get; set; }
    public int? AssignedEmployeeId { get; set; }
    public RequestStatus Status { get; set; } = RequestStatus.New;
    public string? ClientNotes { get; set; }
    public string? AdminNotes { get; set; }
    public string? RejectionReason { get; set; }
    public decimal ServicePrice { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? EstimatedCompletionAt { get; set; }

    public Service Service { get; set; } = null!;
    public Client Client { get; set; } = null!;
    public Employee? AssignedEmployee { get; set; }
    public ICollection<ServiceRequestFile> Files { get; set; } = [];
    public ICollection<RequestStatusHistory> StatusHistory { get; set; } = [];
    public Payment? Payment { get; set; }
    public Review? Review { get; set; }
}
