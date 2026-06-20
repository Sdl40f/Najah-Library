using SmartAdmin.Domain.Enums;

namespace SmartAdmin.Domain.Entities;

public class RequestStatusHistory
{
    public int Id { get; set; }
    public int RequestId { get; set; }
    public RequestStatus Status { get; set; }
    public string? Note { get; set; }
    public string ChangedByUserId { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    public ServiceRequest Request { get; set; } = null!;
}
